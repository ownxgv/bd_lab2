use online_shop;

db.products.deleteMany({});

db.products.insertOne({
  _id: 1,
  name: "Smartphone X",
  price: 15000.00,
  reviews: [],
  recommended: [2, 5, 7]
});

for (let i = 0; i < 10000; i++) {
  db.products.updateOne(
    { _id: 1 },
    {
      $push: {
        reviews: {
          user_email: "auto" + i + "@example.com",
          rating: 1 + (i % 5),
          text: "Auto generated review " + i,
          created_at: new Date()
        }
      }
    }
  );
}
