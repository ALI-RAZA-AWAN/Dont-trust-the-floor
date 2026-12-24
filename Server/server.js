const express = require("express");
const fs = require("fs");
const crypto = require("crypto");

const app = express();
app.use(express.json());

const FILE = "./users.json";
const loadUsers = () => (fs.existsSync(FILE) ? JSON.parse(fs.readFileSync(FILE, "utf8")) : []);
const saveUsers = (u) => fs.writeFileSync(FILE, JSON.stringify(u, null, 2));
const hash = (p) => crypto.scryptSync(p, "game_salt", 64).toString("hex");

app.post("/register", (req, res) => {
  const { username, password } = req.body || {};
  if (!username || !password) return res.status(400).json({ ok: false, msg: "Missing fields" });

  const users = loadUsers();
  if (users.some((x) => x.username === username))
    return res.status(409).json({ ok: false, msg: "User exists" });

  users.push({ username, password: hash(password) });
  saveUsers(users);
  res.json({ ok: true, msg: "Registered" });
});

app.post("/login", (req, res) => {
  const { username, password } = req.body || {};
  const u = loadUsers().find((x) => x.username === username && x.password === hash(password));
  if (!u) return res.status(401).json({ ok: false, msg: "Invalid login" });
  res.json({ ok: true, msg: "Logged in" });
});

app.listen(3000, () => console.log("Auth server on :3000"));