using Dapper;
using DataAccessLayer.Abstract;
using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntitiyLayer.Enums;
using EntitiyLayer.DTOs;
namespace DataAccessLayer.Concrete
{
    public class DapperCardRepository : DapperGenericRepository<Card>, ICardDal
    {
        public DapperCardRepository(DbConnectionFactory connectionFactory) : base(connectionFactory)
        {

        }

        public List<Card> GetCardsByUserId(int userId)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "SELECT * FROM Cards WHERE UserId = @UserId AND IsActive=1";
            return connection.Query<Card>(sql, new { UserId = userId }).ToList();
        }
        public int GetActiveCardCount(int userId)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                // Sadece AKTİF olan kartları sayıyoruz
                string sql = "SELECT COUNT(*) FROM Cards WHERE UserId = @UserId AND IsActive = 1";
                return connection.ExecuteScalar<int>(sql, new { UserId = userId });
            }
        }
        public Card GetCardWithUser(int id)
        {

            using var connection = _connectionFactory.CreateConnection();
            var testCard = connection.QueryFirstOrDefault<Card>("SELECT * FROM Cards WHERE Id = @Id", new { Id = id });
            if (testCard == null)
            {
                // Debug'da buraya düşerse veritabanında bu ID ile kayıt yok demektir!
                return null;
            }
            string sql = @"SELECT c.* , u.* FROM Cards c INNER JOIN Users u ON c.UserId=u.Id WHERE c.Id=@CardId";
            var card = connection.Query<Card, User, Card>(
            sql,
            (card, user) =>
            {
                card.User = user;
                return card;
            },
            new { CardId = id }, splitOn: "Id").FirstOrDefault();

            return card;

        }
        public void AddBalanceToCard(int cardId, decimal amount, decimal promoAmount, string description = "Kullanıcı bakiye yüklemesi")
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open(); // Transaction başlatmak için bağlantının açık olması şarttır

                // İşlemi güvence altına alan Transaction bloğunu başlatıyoruz
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string updateCardSql = "UPDATE Cards SET Balance = Balance + @Amount WHERE Id = @CardId";
                        connection.Execute(updateCardSql, new { Amount = amount, CardId = cardId }, transaction);
                        if (promoAmount > 0)
                        {
                            string updateUserPromoSql = @"
                            UPDATE Users 
                            SET CashbackBalance = CashbackBalance + @PromoAmount 
                            WHERE Id = (SELECT UserId FROM Cards WHERE Id = @CardId)";
                            connection.Execute(updateUserPromoSql, new { PromoAmount = promoAmount, CardId = cardId }, transaction);
                        }

                        string insertLogSql = @"INSERT INTO CardTransactions (CardId, Amount, TransactionType, TransactionDate, Description) 
                        VALUES (@CardId, @Amount, @TransactionType, @Date, @Description)";

                        connection.Execute(insertLogSql, new
                        {
                            CardId = cardId,
                            Amount = amount,
                            TransactionType = TransactionType.Deposit,
                            Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            Description = description
                        }, transaction);
                        if (promoAmount > 0)
                        {
                            connection.Execute(insertLogSql, new
                            {
                                CardId = cardId,
                                Amount = promoAmount,
                                // Eğer Enum'unda Cashback yoksa şimdilik string veya uygun bir tip yazabilirsin
                                TransactionType = TransactionType.Cashback, // Veya Deposit kalıp Description değişebilir
                                Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                Description = "Kampanya Kazanımı (Kumbara)"
                            }, transaction);
                        }
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Bakiye yükleme işlemi sırasında bir hata oluştu ve işlem iptal edildi.", ex);
                    }
                }
            }
        }
        public decimal GetTotalBalanceByUserId(int userId)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT SUM(Balance) FROM Cards WHERE UserId = @UserId AND IsActive = 1";

                // DİKKAT: decimal yanına soru işareti (?) koyarak "NULL gelebilir, hazırlıklıyım" diyoruz.
                var result = connection.QuerySingleOrDefault<decimal?>(sql, new { UserId = userId });

                // Eğer result NULL ise (yani hiç kart yoksa) 0 dön, doluysa içindeki değeri dön.
                return result ?? 0;
            }
        }
        public List<TransactionHistoryDto> GetAllTransactionsForAdmin()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                // SQL Sorgusu: 3 tabloyu birleştirip tek bir "Düz" liste alıyoruz
                string sql = @"
            SELECT 
                ct.Id AS TransactionId,
                u.FirstName || ' ' || u.LastName AS FullName, 
                c.CardNumber,
                ct.Amount,
                ct.TransactionType,
                strftime('%d.%m.%Y %H:%M', ct.TransactionDate) AS TransactionDate,
                ct.Description
            FROM CardTransactions ct
            INNER JOIN Cards c ON ct.CardId = c.Id
            INNER JOIN Users u ON c.UserId = u.Id
            ORDER BY ct.TransactionDate DESC";

                return connection.Query<TransactionHistoryDto>(sql).ToList();
            }
        }
        public List<TransactionHistoryDto> GetTransactionsByUserId(int userId)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = @"
        SELECT 
            ct.Id AS TransactionId,
            u.FirstName || ' ' || u.LastName AS FullName, 
            c.CardNumber,
            ct.Amount,
            ct.TransactionType,
            strftime('%d.%m.%Y %H:%M', ct.TransactionDate) AS TransactionDate,
            ct.Description
        FROM CardTransactions ct
        INNER JOIN Cards c ON ct.CardId = c.Id
        INNER JOIN Users u ON c.UserId = u.Id
        WHERE c.UserId = @UserId 
        ORDER BY ct.TransactionDate DESC";

                return connection.Query<TransactionHistoryDto>(sql, new { UserId = userId }).ToList();
            }
        }
        public void TransferMoneyBetweenCards(int senderCardId, int receiverCardId, decimal amount)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                // Güvenlik kalkanımızı (Transaction) başlatıyoruz
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. GÖNDEREN KARTTAN PARAYI DÜŞ (- Eksi bakiye kontrolü Business'ta yapılacak)
                        string deductSql = "UPDATE Cards SET Balance = Balance - @Amount WHERE Id = @SenderId";
                        connection.Execute(deductSql, new { Amount = amount, SenderId = senderCardId }, transaction);

                        // 2. ALICI KARTA PARAYI EKLE (+ Artı)
                        string addSql = "UPDATE Cards SET Balance = Balance + @Amount WHERE Id = @ReceiverId";
                        connection.Execute(addSql, new { Amount = amount, ReceiverId = receiverCardId }, transaction);

                        // 3. LOGLAMA: Gönderen için "Para Çıkışı" (Withdrawal)
                        string logSql = @"INSERT INTO CardTransactions (CardId, Amount, TransactionType, TransactionDate, Description) 
                                  VALUES (@CardId, @Amount, @Type, @Date, @Desc)";

                        connection.Execute(logSql, new
                        {
                            CardId = senderCardId,
                            Amount = amount,
                            Type = TransactionType.Withdrawal, // Enum'da Withdrawal (Çekim/Çıkış) olmalı
                            Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            Desc = $"#{receiverCardId} numaralı karta transfer gönderildi."
                        }, transaction);

                        // 4. LOGLAMA: Alıcı için "Para Girişi" (Deposit)
                        connection.Execute(logSql, new
                        {
                            CardId = receiverCardId,
                            Amount = amount,
                            Type = TransactionType.Deposit, // Enum'da Deposit (Yükleme/Giriş) olmalı
                            Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            Desc = $"#{senderCardId} numaralı karttan transfer geldi."
                        }, transaction);


                        // EĞER 4 İŞLEM DE KUSURSUZ ÇALIŞTIYSA: Mühürle!
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        // EN UFAK HATADA: Her şeyi geri al (Para uzay boşluğuna gitmesin)
                        transaction.Rollback();
                        throw new Exception("Transfer sırasında kritik bir hata oluştu, işlem tamamen iptal edildi.", ex);
                    }
                }
            }
        }
        public void DeductBalanceFromCard(int cardId, decimal amount)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. KARTTAN PARAYI DÜŞ (-)
                        string updateCardSql = "UPDATE Cards SET Balance = Balance - @Amount WHERE Id = @CardId";
                        connection.Execute(updateCardSql, new { Amount = amount, CardId = cardId }, transaction);

                        // 2. İŞLEM GEÇMİŞİNE (LOG) "KESİNTİ" OLARAK YAZ
                        string insertLogSql = @"INSERT INTO CardTransactions (CardId, Amount, TransactionType, TransactionDate, Description) 
                                        VALUES (@CardId, @Amount, @TransactionType, @Date, @Description)";

                        connection.Execute(insertLogSql, new
                        {
                            CardId = cardId,
                            Amount = amount,
                            // Enum'da Withdrawal, Deduction veya TransferOut ne kullanıyorsan onu seçmelisin
                            TransactionType = TransactionType.Withdrawal,
                            Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            Description = "Sistem Yöneticisi (Admin) tarafından bakiye düşümü yapıldı."
                        }, transaction);

                        // 3. HER ŞEY BAŞARILIYSA MÜHÜRLE
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        // HATA DURUMUNDA GERİ AL
                        transaction.Rollback();
                        throw new Exception("Bakiye düşme işlemi sırasında bir hata oluştu ve işlem iptal edildi.", ex);
                    }
                }
            }
        }
        public List<Card> GetAllCardsWithUsers()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                // Tüm aktif kartları ve o kartların sahiplerini (Users) birleştirerek çekiyoruz
                string sql = @"
            SELECT c.*, u.* FROM Cards c 
            INNER JOIN Users u ON c.UserId = u.Id 
            WHERE c.IsActive = 1"; // Sadece iptal edilmemiş (aktif) kartlar gelsin

                var cards = connection.Query<Card, User, Card>(
                    sql,
                    (card, user) =>
                    {
                        card.User = user; // Kart nesnesinin içindeki User özelliğine, veritabanından gelen User'ı doldur
                        return card;
                    },
                    splitOn: "Id" // Tabloları birbirinden ayırdığımız kolon
                ).ToList();

                return cards;
            }
        }
        public Card GetCardByCardNumber(string cardNumber)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT * FROM Cards WHERE CardNumber = @CardNumber AND IsActive = 1";
                return connection.QuerySingleOrDefault<Card>(sql, new { CardNumber = cardNumber });
            }
        }

        public List<Card> GetCardsForAutoLoad()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT * FROM Cards WHERE IsActive=1 AND  IsAutoLoadActive=1 AND Balance<15";
                return connection.Query<Card>(sql).ToList();
            }
        }
        public void UpdateAutoLoadStatus(int cardId, bool status)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "UPDATE Cards SET IsAutoLoadActive = @Status WHERE Id = @CardId";
                connection.Execute(sql, new { Status = status, CardId = cardId });
            }
        }

    }
}
