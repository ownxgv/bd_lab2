db.products.find(
  { _id: 1 },
  { name: 1, price: 1, reviews: 1, recommended: 1 }
);

db.products.updateOne(
  { _id: 1 },
  {
    $push: {
      reviews: {
        user_email: "newuser@example.com",
        rating: 5,
        text: "Everything is fine",
        created_at: new Date()
      }
    }
  }
);
