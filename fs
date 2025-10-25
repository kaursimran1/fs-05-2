// server.js

const express = require('express');
const mongoose = require('mongoose');
const app = express();

// Middleware to parse JSON
app.use(express.json());

// 1. Connect to MongoDB
mongoose.connect('mongodb://localhost:27017/studentDB', {
    useNewUrlParser: true,
    useUnifiedTopology: true
}).then(() => console.log("MongoDB connected"))
  .catch(err => console.log(err));

// 2. Define Student Model (Model)
const studentSchema = new mongoose.Schema({
    name: { type: String, required: true },
    age: { type: Number, required: true },
    course: { type: String, required: true }
});
const Student = mongoose.model('Student', studentSchema);

// 3. Controller functions (Controller)
const studentController = {
    // Create a student
    createStudent: async (req, res) => {
        try {
            const student = new Student(req.body);
            const saved = await student.save();
            res.status(201).json(saved);
        } catch (err) {
            res.status(400).json({ error: err.message });
        }
    },

    // Get all students
    getAllStudents: async (req, res) => {
        try {
            const students = await Student.find();
            res.json(students);
        } catch (err) {
            res.status(500).json({ error: err.message });
        }
    },

    // Get single student by ID
    getStudentById: async (req, res) => {
        try {
            const student = await Student.findById(req.params.id);
            if (!student) return res.status(404).json({ message: "Student not found" });
            res.json(student);
        } catch (err) {
            res.status(500).json({ error: err.message });
        }
    },

    // Update student by ID
    updateStudent: async (req, res) => {
        try {
            const updated = await Student.findByIdAndUpdate(req.params.id, req.body, { new: true });
            if (!updated) return res.status(404).json({ message: "Student not found" });
            res.json(updated);
        } catch (err) {
            res.status(400).json({ error: err.message });
        }
    },

    // Delete student by ID
    deleteStudent: async (req, res) => {
        try {
            const deleted = await Student.findByIdAndDelete(req.params.id);
            if (!deleted) return res.status(404).json({ message: "Student not found" });
            res.json({ message: "Student deleted successfully" });
        } catch (err) {
            res.status(500).json({ error: err.message });
        }
    }
};

// 4. Routes (Routes)
app.post('/students', studentController.createStudent);
app.get('/students', studentController.getAllStudents);
app.get('/students/:id', studentController.getStudentById);
app.put('/students/:id', studentController.updateStudent);
app.delete('/students/:id', studentController.deleteStudent);

// 5. Start the server
const PORT = process.env.PORT || 3000;
app.listen(PORT, () => console.log(`Server running on port ${PORT}`));
