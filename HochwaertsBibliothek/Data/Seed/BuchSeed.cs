using Microsoft.EntityFrameworkCore;
using HochwaertsBibliothek.Models;

namespace HochwaertsBibliothek.Data.Seed
{
    public static class BuchSeed
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Buch>().HasData(

                // 1
                new Buch
                {
                    BuchId = 1,
                    Titel = "Autobiography; The Journal; The Fruits of Solitude",
                    Autor = "Benjamin Franklin, John Woolman, William Penn",
                    ISBN = "978-1-59308-050-9",
                    Erscheinungsjahr = 1771, // Franklin Autobiography (ältestes Werk)
                    Klappentext = null,
                    Inhalt = null
                },

                // 2
                new Buch
                {
                    BuchId = 2,
                    Titel = "Plato, Epictetus, Marcus Aurelius",
                    Autor = "Plato, Epictetus, Marcus Aurelius",
                    ISBN = "978-1-59308-051-6",
                    Erscheinungsjahr = -380, // Platon (ältestes Werk)
                    Klappentext = null,
                    Inhalt = null
                },

                // 3
                new Buch
                {
                    BuchId = 3,
                    Titel = "Essays; English Traits; Areopagitica; Religio Medici",
                    Autor = "Francis Bacon, John Milton, Sir Thomas Browne",
                    ISBN = "978-1-59308-052-3",
                    Erscheinungsjahr = 1625, // Bacons Essays (ältestes Werk)
                    Klappentext = null,
                    Inhalt = null
                },

                // 4
                new Buch
                {
                    BuchId = 4,
                    Titel = "Complete Poetical Works of John Milton",
                    Autor = "John Milton",
                    ISBN = "978-1-59308-053-0",
                    Erscheinungsjahr = 1645,
                    Klappentext = null,
                    Inhalt = null
                },

                // 5
                new Buch
                {
                    BuchId = 5,
                    Titel = "Essays and English Traits by Ralph Waldo Emerson",
                    Autor = "Ralph Waldo Emerson",
                    ISBN = "978-1-59308-054-7",
                    Erscheinungsjahr = 1841,
                    Klappentext = null,
                    Inhalt = null
                },

                // 6
                new Buch
                {
                    BuchId = 6,
                    Titel = "Poems and Songs of Robert Burns",
                    Autor = "Robert Burns",
                    ISBN = "978-1-59308-055-4",
                    Erscheinungsjahr = 1786,
                    Klappentext = null,
                    Inhalt = null
                },

                // 7
                new Buch
                {
                    BuchId = 7,
                    Titel = "The Confessions of St. Augustine; The Imitation of Christ",
                    Autor = "Augustine of Hippo, Thomas à Kempis",
                    ISBN = "978-1-59308-056-1",
                    Erscheinungsjahr = 397, // Confessiones
                    Klappentext = null,
                    Inhalt = null
                },

                // 8
                new Buch
                {
                    BuchId = 8,
                    Titel = "The Dramatic Works of Sophocles",
                    Autor = "Sophocles",
                    ISBN = "978-1-59308-057-8",
                    Erscheinungsjahr = -440,
                    Klappentext = null,
                    Inhalt = null
                },

                // 9
                new Buch
                {
                    BuchId = 9,
                    Titel = "Cicero: On Friendship, On Old Age; Letters of Pliny",
                    Autor = "Cicero, Pliny the Younger",
                    ISBN = "978-1-59308-058-5",
                    Erscheinungsjahr = -44, // Cicero (ältestes Werk)
                    Klappentext = null,
                    Inhalt = null
                },

                // 10
                new Buch
                {
                    BuchId = 10,
                    Titel = "The Wealth of Nations",
                    Autor = "Adam Smith",
                    ISBN = "978-1-59308-059-2",
                    Erscheinungsjahr = 1776,
                    Klappentext = null,
                    Inhalt = null
                },

                // 11
                new Buch
                {
                    BuchId = 11,
                    Titel = "The Origin of Species",
                    Autor = "Charles Darwin",
                    ISBN = "978-1-59308-060-8",
                    Erscheinungsjahr = 1859,
                    Klappentext = null,
                    Inhalt = null
                },

                // 12
                new Buch
                {
                    BuchId = 12,
                    Titel = "Plutarch's Lives",
                    Autor = "Plutarch",
                    ISBN = "978-1-59308-061-5",
                    Erscheinungsjahr = 100, // ca. 1.–2. Jh.
                    Klappentext = null,
                    Inhalt = null
                },

                // 13
                new Buch
                {
                    BuchId = 13,
                    Titel = "The Aeneid of Virgil",
                    Autor = "Virgil",
                    ISBN = "978-1-59308-062-2",
                    Erscheinungsjahr = -19,
                    Klappentext = null,
                    Inhalt = null
                },

                // 14
                new Buch
                {
                    BuchId = 14,
                    Titel = "Don Quixote, Part I",
                    Autor = "Miguel de Cervantes",
                    ISBN = "978-1-59308-063-9",
                    Erscheinungsjahr = 1605,
                    Klappentext = null,
                    Inhalt = null
                },

                // 15
                new Buch
                {
                    BuchId = 15,
                    Titel = "The Pilgrim's Progress; The Lives of Donne and Herbert",
                    Autor = "John Bunyan, Izaak Walton",
                    ISBN = "978-1-59308-064-6",
                    Erscheinungsjahr = 1678, // Pilgrim's Progress
                    Klappentext = null,
                    Inhalt = null
                },

                // 16
                new Buch
                {
                    BuchId = 16,
                    Titel = "One Thousand and One Nights",
                    Autor = "Anonymous; translated by Richard F. Burton",
                    ISBN = "978-1-59308-065-3",
                    Erscheinungsjahr = 800, // früheste arabische Fassung
                    Klappentext = null,
                    Inhalt = null
                },

                // 17
                new Buch
                {
                    BuchId = 17,
                    Titel = "Aesop's Fables; Grimm's Fairy Tales; Andersen's Fairy Tales",
                    Autor = "Aesop, Brothers Grimm, Hans Christian Andersen",
                    ISBN = "978-1-59308-066-0",
                    Erscheinungsjahr = -600, // Aesop (ältestes Werk)
                    Klappentext = null,
                    Inhalt = null
                },

                // 18
                new Buch
                {
                    BuchId = 18,
                    Titel = "Plays of Shakespeare and Others",
                    Autor = "John Dryden, Richard Brinsley Sheridan, Oliver Goldsmith, Percy Bysshe Shelley, Robert Browning, Lord Byron",
                    ISBN = "978-1-59308-067-7",
                    Erscheinungsjahr = 1677, // Dryden (ältestes Werk)
                    Klappentext = null,
                    Inhalt = null
                },

                // 19
                new Buch
                {
                    BuchId = 19,
                    Titel = "Goethe's Faust; Marlowe's Doctor Faustus",
                    Autor = "Johann Wolfgang von Goethe, Christopher Marlowe",
                    ISBN = "978-1-59308-068-4",
                    Erscheinungsjahr = 1604, // Marlowe (ältestes Werk)
                    Klappentext = null,
                    Inhalt = null
                },

                // 20
                new Buch
                {
                    BuchId = 20,
                    Titel = "The Divine Comedy",
                    Autor = "Dante Alighieri",
                    ISBN = "978-1-59308-069-1",
                    Erscheinungsjahr = 1320,
                    Klappentext = null,
                    Inhalt = null
                },
                                // 21
                new Buch
                {
                    BuchId = 21,
                    Titel = "The Betrothed",
                    Autor = "Alessandro Manzoni",
                    ISBN = "978-1-59308-070-7",
                    Erscheinungsjahr = 1827,
                    Klappentext = null,
                    Inhalt = null
                },

                // 22
                new Buch
                {
                    BuchId = 22,
                    Titel = "The Odyssey of Homer",
                    Autor = "Homer",
                    ISBN = "978-1-59308-071-4",
                    Erscheinungsjahr = -700,
                    Klappentext = null,
                    Inhalt = null
                },

                // 23
                new Buch
                {
                    BuchId = 23,
                    Titel = "Two Years Before the Mast",
                    Autor = "Richard Henry Dana Jr.",
                    ISBN = "978-1-59308-072-1",
                    Erscheinungsjahr = 1840,
                    Klappentext = null,
                    Inhalt = null
                },

                // 24
                new Buch
                {
                    BuchId = 24,
                    Titel = "Burke's On Taste; On the Sublime and Beautiful; Reflections on the French Revolution; Letter to a Noble Lord",
                    Autor = "Edmund Burke",
                    ISBN = "978-1-59308-073-8",
                    Erscheinungsjahr = 1757, // On Taste
                    Klappentext = null,
                    Inhalt = null
                },

                // 25
                new Buch
                {
                    BuchId = 25,
                    Titel = "Mill's Autobiography; On Liberty; Carlyle's Characteristics, Inaugural Address, and Life of Sir Walter Scott",
                    Autor = "John Stuart Mill, Thomas Carlyle",
                    ISBN = "978-1-59308-074-5",
                    Erscheinungsjahr = 1859, // On Liberty
                    Klappentext = null,
                    Inhalt = null
                },

                // 26
                new Buch
                {
                    BuchId = 26,
                    Titel = "The Voyage of the Beagle",
                    Autor = "Charles Darwin",
                    ISBN = "978-1-59308-075-2",
                    Erscheinungsjahr = 1839,
                    Klappentext = null,
                    Inhalt = null
                },

                // 27
                new Buch
                {
                    BuchId = 27,
                    Titel = "Scientific Papers: Physics, Chemistry, Astronomy",
                    Autor = "Michael Faraday, Hermann von Helmholtz, Lord Kelvin, Simon Newcomb, et al.",
                    ISBN = "978-1-59308-076-9",
                    Erscheinungsjahr = 1821, // Faraday early papers
                    Klappentext = null,
                    Inhalt = null
                },

                // 28
                new Buch
                {
                    BuchId = 28,
                    Titel = "The Autobiography of Benvenuto Cellini",
                    Autor = "Benvenuto Cellini",
                    ISBN = "978-1-59308-077-6",
                    Erscheinungsjahr = 1563,
                    Klappentext = null,
                    Inhalt = null
                },

                // 29
                new Buch
                {
                    BuchId = 29,
                    Titel = "Literary and Philosophical Essays",
                    Autor = "Blaise Pascal, Francis Bacon, David Hume, Jonathan Swift, et al.",
                    ISBN = "978-1-59308-078-3",
                    Erscheinungsjahr = 1625, // Bacon Essays (ältestes Werk)
                    Klappentext = null,
                    Inhalt = null
                },

                // 30
                new Buch
                {
                    BuchId = 30,
                    Titel = "Voyages and Travels: Ancient and Modern",
                    Autor = "Herodotus, Marco Polo, Captain James Cook, et al.",
                    ISBN = "978-1-59308-079-0",
                    Erscheinungsjahr = -440, // Herodotus
                    Klappentext = null,
                    Inhalt = null
                },

                // 31
                new Buch
                {
                    BuchId = 31,
                    Titel = "Philosophic Classics: Descartes, Spinoza, Voltaire, Rousseau",
                    Autor = "René Descartes, Voltaire, Jean-Jacques Rousseau, Thomas Hobbes",
                    ISBN = "978-1-59308-080-6",
                    Erscheinungsjahr = 1637, // Discours de la méthode
                    Klappentext = null,
                    Inhalt = null
                },

                // 32
                new Buch
                {
                    BuchId = 32,
                    Titel = "Chronicles and Romances: Froissart, Malory, Holinshed",
                    Autor = "Jean Froissart, Sir Thomas Malory, Raphael Holinshed",
                    ISBN = "978-1-59308-081-3",
                    Erscheinungsjahr = 1370, // Froissart
                    Klappentext = null,
                    Inhalt = null
                },

                // 33
                new Buch
                {
                    BuchId = 33,
                    Titel = "Machiavelli, More, Luther, and Roper",
                    Autor = "Niccolò Machiavelli, Thomas More, Martin Luther, William Roper",
                    ISBN = "978-1-59308-082-0",
                    Erscheinungsjahr = 1513, // Der Fürst
                    Klappentext = null,
                    Inhalt = null
                },

                // 34
                new Buch
                {
                    BuchId = 34,
                    Titel = "Philosophic Classics: Locke, Berkeley, Hume",
                    Autor = "John Locke, George Berkeley, David Hume",
                    ISBN = "978-1-59308-083-7",
                    Erscheinungsjahr = 1689, // Locke
                    Klappentext = null,
                    Inhalt = null
                },

                // 35
                new Buch
                {
                    BuchId = 35,
                    Titel = "Medical Writings: Harvey, Jenner, Lister, Pasteur",
                    Autor = "William Harvey, Edward Jenner, Joseph Lister, Louis Pasteur",
                    ISBN = "978-1-59308-084-4",
                    Erscheinungsjahr = 1628, // Harvey
                    Klappentext = null,
                    Inhalt = null
                },

                // 36
                new Buch
                {
                    BuchId = 36,
                    Titel = "Prefaces and Prologues to Famous Books",
                    Autor = "Various Authors",
                    ISBN = "978-1-59308-085-1",
                    Erscheinungsjahr = 1470, // earliest printing prefaces
                    Klappentext = null,
                    Inhalt = null
                },

                // 37
                new Buch
                {
                    BuchId = 37,
                    Titel = "English Poetry I: From Chaucer to Gray",
                    Autor = "Geoffrey Chaucer, Edmund Spenser, William Shakespeare, John Milton, Alexander Pope, Thomas Gray, et al.",
                    ISBN = "978-1-59308-086-8",
                    Erscheinungsjahr = 1387, // Canterbury Tales
                    Klappentext = null,
                    Inhalt = null
                },

                // 38
                new Buch
                {
                    BuchId = 38,
                    Titel = "English Poetry II: From Collins to Fitzgerald",
                    Autor = "William Collins, William Cowper, George Crabbe, Lord Byron, Percy Bysshe Shelley, John Keats, Edward FitzGerald, et al.",
                    ISBN = "978-1-59308-087-5",
                    Erscheinungsjahr = 1746, // Collins
                    Klappentext = null,
                    Inhalt = null
                },

                // 39
                new Buch
                {
                    BuchId = 39,
                    Titel = "English Poetry III: From Tennyson to Whitman",
                    Autor = "Alfred Lord Tennyson, Robert Browning, Elizabeth Barrett Browning, Walt Whitman, et al.",
                    ISBN = "978-1-59308-088-2",
                    Erscheinungsjahr = 1830, // Tennyson early poems
                    Klappentext = null,
                    Inhalt = null
                },

                // 40
                new Buch
                {
                    BuchId = 40,
                    Titel = "American Historical Documents: 1000–1904",
                    Autor = "Various; ed. Charles W. Eliot",
                    ISBN = "978-1-59308-089-9",
                    Erscheinungsjahr = 1000, // earliest included
                    Klappentext = null,
                    Inhalt = null
                },
                // 41
                new Buch
                {
                    BuchId = 41,
                    Titel = "Sacred Writings I",
                    Autor = "Various Authors",
                    ISBN = "978-1-59308-090-5",
                    Erscheinungsjahr = -500, // früheste Texte
                    Klappentext = null,
                    Inhalt = null
                },

                // 42
                new Buch
                {
                    BuchId = 42,
                    Titel = "Sacred Writings II",
                    Autor = "Confucius, Xenophon, Zoroaster, Snorri Sturluson",
                    ISBN = "978-1-59308-091-2",
                    Erscheinungsjahr = -500, // Konfuzius (ältestes Werk)
                    Klappentext = null,
                    Inhalt = null
                },

                // 43
                new Buch
                {
                    BuchId = 43,
                    Titel = "Elizabethan Drama I",
                    Autor = "Christopher Marlowe, Ben Jonson, Thomas Dekker, et al.",
                    ISBN = "978-1-59308-092-9",
                    Erscheinungsjahr = 1590,
                    Klappentext = null,
                    Inhalt = null
                },

                // 44
                new Buch
                {
                    BuchId = 44,
                    Titel = "Elizabethan Drama II",
                    Autor = "John Webster, Thomas Middleton, John Ford, et al.",
                    ISBN = "978-1-59308-093-6",
                    Erscheinungsjahr = 1610,
                    Klappentext = null,
                    Inhalt = null
                },

                // 45
                new Buch
                {
                    BuchId = 45,
                    Titel = "Pascal's Thoughts; Minor Works",
                    Autor = "Blaise Pascal",
                    ISBN = "978-1-59308-094-3",
                    Erscheinungsjahr = 1670,
                    Klappentext = null,
                    Inhalt = null
                },

                // 46
                new Buch
                {
                    BuchId = 46,
                    Titel = "Epic and Saga: The Nibelungenlied, The Song of Roland, The Story of the Volsungs",
                    Autor = "Anonymous",
                    ISBN = "978-1-59308-095-0",
                    Erscheinungsjahr = 1200, // Nibelungenlied
                    Klappentext = null,
                    Inhalt = null
                },

                // 47
                new Buch
                {
                    BuchId = 47,
                    Titel = "The Harvard Classics Guide",
                    Autor = "Charles W. Eliot, William Allan Neilson, et al.",
                    ISBN = "978-1-59308-096-7",
                    Erscheinungsjahr = 1909,
                    Klappentext = null,
                    Inhalt = null
                },

                // 48
                new Buch
                {
                    BuchId = 48,
                    Titel = "Lectures on The Harvard Classics",
                    Autor = "Various Lecturers",
                    ISBN = "978-1-59308-097-4",
                    Erscheinungsjahr = 1910,
                    Klappentext = null,
                    Inhalt = null
                },

                // 49
                new Buch
                {
                    BuchId = 49,
                    Titel = "The History of Tom Jones, a Foundling (Volume 1)",
                    Autor = "Henry Fielding",
                    ISBN = "978-0-14-043917-5",
                    Erscheinungsjahr = 1749,
                    Klappentext = null,
                    Inhalt = null
                },

                // 50
                new Buch
                {
                    BuchId = 50,
                    Titel = "The History of Tom Jones, a Foundling (Volume 2)",
                    Autor = "Henry Fielding",
                    ISBN = "978-0-14-043918-2",
                    Erscheinungsjahr = 1749,
                    Klappentext = null,
                    Inhalt = null
                }

            ); // Ende HasData
        }
    }
}
