using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HochwaertsBibliothek.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IstSchueler = table.Column<bool>(type: "bit", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Buecher",
                columns: table => new
                {
                    BuchId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Autor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Erscheinungsjahr = table.Column<int>(type: "int", nullable: true),
                    ISBN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Klappentext = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Inhalt = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Buecher", x => x.BuchId);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Verleihobjekte",
                columns: table => new
                {
                    VerleihobjektId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuchId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Beschaedigungsgrad = table.Column<int>(type: "int", nullable: false),
                    VerschollenSeit = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Verleihobjekte", x => x.VerleihobjektId);
                    table.ForeignKey(
                        name: "FK_Verleihobjekte_Buecher_BuchId",
                        column: x => x.BuchId,
                        principalTable: "Buecher",
                        principalColumn: "BuchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ausleihen",
                columns: table => new
                {
                    AusleiheId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VerleihobjektId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Ausleihdatum = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Faelligkeitsdatum = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Rueckgabedatum = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IstAbgeschlossen = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ausleihen", x => x.AusleiheId);
                    table.ForeignKey(
                        name: "FK_Ausleihen_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Ausleihen_Verleihobjekte_VerleihobjektId",
                        column: x => x.VerleihobjektId,
                        principalTable: "Verleihobjekte",
                        principalColumn: "VerleihobjektId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Mahnungen",
                columns: table => new
                {
                    MahnungId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AusleiheId = table.Column<int>(type: "int", nullable: false),
                    Betrag = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Mahndatum = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Mahnstufe = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mahnungen", x => x.MahnungId);
                    table.ForeignKey(
                        name: "FK_Mahnungen_Ausleihen_AusleiheId",
                        column: x => x.AusleiheId,
                        principalTable: "Ausleihen",
                        principalColumn: "AusleiheId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Buecher",
                columns: new[] { "BuchId", "Autor", "Erscheinungsjahr", "ISBN", "Inhalt", "Klappentext", "Titel" },
                values: new object[,]
                {
                    { 1, "Benjamin Franklin, John Woolman, William Penn", 1771, "978-1-59308-050-9", null, null, "Autobiography; The Journal; The Fruits of Solitude" },
                    { 2, "Plato, Epictetus, Marcus Aurelius", -380, "978-1-59308-051-6", null, null, "Plato, Epictetus, Marcus Aurelius" },
                    { 3, "Francis Bacon, John Milton, Sir Thomas Browne", 1625, "978-1-59308-052-3", null, null, "Essays; English Traits; Areopagitica; Religio Medici" },
                    { 4, "John Milton", 1645, "978-1-59308-053-0", null, null, "Complete Poetical Works of John Milton" },
                    { 5, "Ralph Waldo Emerson", 1841, "978-1-59308-054-7", null, null, "Essays and English Traits by Ralph Waldo Emerson" },
                    { 6, "Robert Burns", 1786, "978-1-59308-055-4", null, null, "Poems and Songs of Robert Burns" },
                    { 7, "Augustine of Hippo, Thomas à Kempis", 397, "978-1-59308-056-1", null, null, "The Confessions of St. Augustine; The Imitation of Christ" },
                    { 8, "Sophocles", -440, "978-1-59308-057-8", null, null, "The Dramatic Works of Sophocles" },
                    { 9, "Cicero, Pliny the Younger", -44, "978-1-59308-058-5", null, null, "Cicero: On Friendship, On Old Age; Letters of Pliny" },
                    { 10, "Adam Smith", 1776, "978-1-59308-059-2", null, null, "The Wealth of Nations" },
                    { 11, "Charles Darwin", 1859, "978-1-59308-060-8", null, null, "The Origin of Species" },
                    { 12, "Plutarch", 100, "978-1-59308-061-5", null, null, "Plutarch's Lives" },
                    { 13, "Virgil", -19, "978-1-59308-062-2", null, null, "The Aeneid of Virgil" },
                    { 14, "Miguel de Cervantes", 1605, "978-1-59308-063-9", null, null, "Don Quixote, Part I" },
                    { 15, "John Bunyan, Izaak Walton", 1678, "978-1-59308-064-6", null, null, "The Pilgrim's Progress; The Lives of Donne and Herbert" },
                    { 16, "Anonymous; translated by Richard F. Burton", 800, "978-1-59308-065-3", null, null, "One Thousand and One Nights" },
                    { 17, "Aesop, Brothers Grimm, Hans Christian Andersen", -600, "978-1-59308-066-0", null, null, "Aesop's Fables; Grimm's Fairy Tales; Andersen's Fairy Tales" },
                    { 18, "John Dryden, Richard Brinsley Sheridan, Oliver Goldsmith, Percy Bysshe Shelley, Robert Browning, Lord Byron", 1677, "978-1-59308-067-7", null, null, "Plays of Shakespeare and Others" },
                    { 19, "Johann Wolfgang von Goethe, Christopher Marlowe", 1604, "978-1-59308-068-4", null, null, "Goethe's Faust; Marlowe's Doctor Faustus" },
                    { 20, "Dante Alighieri", 1320, "978-1-59308-069-1", null, null, "The Divine Comedy" },
                    { 21, "Alessandro Manzoni", 1827, "978-1-59308-070-7", null, null, "The Betrothed" },
                    { 22, "Homer", -700, "978-1-59308-071-4", null, null, "The Odyssey of Homer" },
                    { 23, "Richard Henry Dana Jr.", 1840, "978-1-59308-072-1", null, null, "Two Years Before the Mast" },
                    { 24, "Edmund Burke", 1757, "978-1-59308-073-8", null, null, "Burke's On Taste; On the Sublime and Beautiful; Reflections on the French Revolution; Letter to a Noble Lord" },
                    { 25, "John Stuart Mill, Thomas Carlyle", 1859, "978-1-59308-074-5", null, null, "Mill's Autobiography; On Liberty; Carlyle's Characteristics, Inaugural Address, and Life of Sir Walter Scott" },
                    { 26, "Charles Darwin", 1839, "978-1-59308-075-2", null, null, "The Voyage of the Beagle" },
                    { 27, "Michael Faraday, Hermann von Helmholtz, Lord Kelvin, Simon Newcomb, et al.", 1821, "978-1-59308-076-9", null, null, "Scientific Papers: Physics, Chemistry, Astronomy" },
                    { 28, "Benvenuto Cellini", 1563, "978-1-59308-077-6", null, null, "The Autobiography of Benvenuto Cellini" },
                    { 29, "Blaise Pascal, Francis Bacon, David Hume, Jonathan Swift, et al.", 1625, "978-1-59308-078-3", null, null, "Literary and Philosophical Essays" },
                    { 30, "Herodotus, Marco Polo, Captain James Cook, et al.", -440, "978-1-59308-079-0", null, null, "Voyages and Travels: Ancient and Modern" },
                    { 31, "René Descartes, Voltaire, Jean-Jacques Rousseau, Thomas Hobbes", 1637, "978-1-59308-080-6", null, null, "Philosophic Classics: Descartes, Spinoza, Voltaire, Rousseau" },
                    { 32, "Jean Froissart, Sir Thomas Malory, Raphael Holinshed", 1370, "978-1-59308-081-3", null, null, "Chronicles and Romances: Froissart, Malory, Holinshed" },
                    { 33, "Niccolò Machiavelli, Thomas More, Martin Luther, William Roper", 1513, "978-1-59308-082-0", null, null, "Machiavelli, More, Luther, and Roper" },
                    { 34, "John Locke, George Berkeley, David Hume", 1689, "978-1-59308-083-7", null, null, "Philosophic Classics: Locke, Berkeley, Hume" },
                    { 35, "William Harvey, Edward Jenner, Joseph Lister, Louis Pasteur", 1628, "978-1-59308-084-4", null, null, "Medical Writings: Harvey, Jenner, Lister, Pasteur" },
                    { 36, "Various Authors", 1470, "978-1-59308-085-1", null, null, "Prefaces and Prologues to Famous Books" },
                    { 37, "Geoffrey Chaucer, Edmund Spenser, William Shakespeare, John Milton, Alexander Pope, Thomas Gray, et al.", 1387, "978-1-59308-086-8", null, null, "English Poetry I: From Chaucer to Gray" },
                    { 38, "William Collins, William Cowper, George Crabbe, Lord Byron, Percy Bysshe Shelley, John Keats, Edward FitzGerald, et al.", 1746, "978-1-59308-087-5", null, null, "English Poetry II: From Collins to Fitzgerald" },
                    { 39, "Alfred Lord Tennyson, Robert Browning, Elizabeth Barrett Browning, Walt Whitman, et al.", 1830, "978-1-59308-088-2", null, null, "English Poetry III: From Tennyson to Whitman" },
                    { 40, "Various; ed. Charles W. Eliot", 1000, "978-1-59308-089-9", null, null, "American Historical Documents: 1000–1904" },
                    { 41, "Various Authors", -500, "978-1-59308-090-5", null, null, "Sacred Writings I" },
                    { 42, "Confucius, Xenophon, Zoroaster, Snorri Sturluson", -500, "978-1-59308-091-2", null, null, "Sacred Writings II" },
                    { 43, "Christopher Marlowe, Ben Jonson, Thomas Dekker, et al.", 1590, "978-1-59308-092-9", null, null, "Elizabethan Drama I" },
                    { 44, "John Webster, Thomas Middleton, John Ford, et al.", 1610, "978-1-59308-093-6", null, null, "Elizabethan Drama II" },
                    { 45, "Blaise Pascal", 1670, "978-1-59308-094-3", null, null, "Pascal's Thoughts; Minor Works" },
                    { 46, "Anonymous", 1200, "978-1-59308-095-0", null, null, "Epic and Saga: The Nibelungenlied, The Song of Roland, The Story of the Volsungs" },
                    { 47, "Charles W. Eliot, William Allan Neilson, et al.", 1909, "978-1-59308-096-7", null, null, "The Harvard Classics Guide" },
                    { 48, "Various Lecturers", 1910, "978-1-59308-097-4", null, null, "Lectures on The Harvard Classics" },
                    { 49, "Henry Fielding", 1749, "978-0-14-043917-5", null, null, "The History of Tom Jones, a Foundling (Volume 1)" },
                    { 50, "Henry Fielding", 1749, "978-0-14-043918-2", null, null, "The History of Tom Jones, a Foundling (Volume 2)" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Ausleihen_UserId",
                table: "Ausleihen",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Ausleihen_VerleihobjektId",
                table: "Ausleihen",
                column: "VerleihobjektId");

            migrationBuilder.CreateIndex(
                name: "IX_Mahnungen_AusleiheId",
                table: "Mahnungen",
                column: "AusleiheId");

            migrationBuilder.CreateIndex(
                name: "IX_Verleihobjekte_BuchId",
                table: "Verleihobjekte",
                column: "BuchId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Mahnungen");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Ausleihen");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Verleihobjekte");

            migrationBuilder.DropTable(
                name: "Buecher");
        }
    }
}
