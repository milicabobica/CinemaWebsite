using Microsoft.EntityFrameworkCore;

namespace CinemaWebsite.Data;

public static class SeedContentTranslations
{
    // Match the original text so edited content never receives an unrelated seed translation.
    private static readonly Dictionary<string, string> Translations = new()
    {
        ["Peter Parker faces a dangerous new enemy as he tries to build a life after the world forgot who he is."] = "Питер Паркер се соочува со опасен нов непријател додека се обидува да изгради нов живот откако светот заборави кој е тој.",
        ["A hopeless romantic gets his wish for love, only to find that the supernatural bargain turns sinister."] = "На еден безнадежен романтичар му се исполнува желбата за љубов, но натприродната спогодба добива злокобен пресврт.",
        ["Mario journeys into space to explore cosmic worlds and face a new galactic challenge."] = "Марио патува во вселената за да истражи космички светови и да се соочи со нов галактички предизвик.",
        ["As Spike joins Jimmy Crystal's gang, Dr. Kelson makes a discovery that could alter the world."] = "Додека Спајк ѝ се придружува на бандата на Џими Кристал, д-р Келсон доаѓа до откритие што би можело да го промени светот.",
        ["Twin brothers return to their Mississippi hometown to open a juke joint, where a supernatural threat awaits."] = "Браќа близнаци се враќаат во својот роден град во Мисисипи за да отворат музички бар, каде што ги очекува натприродна закана.",
        ["Clark Kent works to reconcile his Kryptonian heritage with the human values that shaped him."] = "Кларк Кент се обидува да го усогласи своето криптонско потекло со човечките вредности што го обликувале.",
        ["Ethan Hunt and his team race to stop a malevolent artificial intelligence from destroying the world."] = "Итан Хант и неговиот тим се тркаат со времето за да спречат злонамерна вештачка интелигенција да го уништи светот.",
        ["A former Formula One driver returns to the grid to help an underdog team compete at the highest level."] = "Поранешен возач во Формула 1 се враќа на патеката за да му помогне на тим аутсајдер да се натпреварува на највисоко ниво.",
        ["A covert team travels to an isolated island to secure dinosaur DNA with lifesaving potential."] = "Таен тим патува на изолиран остров за да обезбеди ДНК од диносауруси со потенцијал да спасува човечки животи.",
        ["A young Viking forms an unexpected friendship with a dragon and challenges generations of tradition."] = "Млад Викинг создава неочекувано пријателство со змеј и ги преиспитува традициите пренесувани со генерации.",
        ["A lonely Hawaiian girl befriends a mischievous alien fugitive and discovers the meaning of family."] = "Осамено девојче од Хаваи се спријателува со немирен вонземјанин во бегство и го открива значењето на семејството.",
        ["Marvel's first family must protect their world from an intergalactic threat."] = "Првото семејство на Марвел мора да го заштити својот свет од меѓугалактичка закана.",
        ["Movie Night Just Got Better: Discover Our New Snack Combos"] = "Филмската вечер станува уште подобра: откријте ги нашите нови комбинации со грицки",
        ["Motion introduces new food and drink combinations created to make your next movie night even better."] = "Motion претставува нови комбинации на храна и пијалаци создадени за вашата следна филмска вечер да биде уште поубава.",
        ["No cinema experience is complete without something to snack on. Motion has expanded its food and drinks selection with new combinations featuring freshly prepared popcorn, refreshing drinks, and popular sweet and savory snacks. The new combos make it easier for visitors to choose everything they need before heading into the screening hall. Options are available for individual visitors as well as friends and families sharing snacks during a movie. Visit our concession area before your next screening and find your perfect movie-night combination."] = "Ниту едно киноискуство не е целосно без нешто за грицкање. Motion ја прошири понудата на храна и пијалаци со нови комбинации од свежо подготвени пуканки, освежителни пијалаци и популарни слатки и солени грицки. Новите комбинации им го олеснуваат изборот на посетителите пред да влезат во киносалата. Достапни се опции и за поединци и за пријатели и семејства што сакаат да споделуваат грицки за време на филмот. Посетете го нашиот штанд за храна и пијалаци пред следната проекција и пронајдете ја совршената комбинација за вашата филмска вечер.",
        ["Food & Drinks"] = "Храна и пијалаци",
        ["Premium Cinema Experience"] = "Премиум киноискуство",
        ["Complete your cinema experience with your favorite movie snacks and refreshing drinks. At Motion, our concession area offers a selection of classic cinema treats and tasty options to enjoy before or during your movie.\n\nFrom freshly prepared popcorn and sweet snacks to soft drinks and refreshing beverages, there’s something for every movie night.\n\nService Highlights:\n• Freshly prepared popcorn\n• Soft drinks and refreshments\n• Sweet and savory snacks\n• Combo menus for easy ordering\n• Quick service before your screening\n• Convenient concession area"] = "Надополнете го вашето киноискуство со омилените филмски грицки и освежителни пијалаци. Во Motion, нашиот штанд нуди избор на класични киноуживања и вкусни опции во кои можете да уживате пред или за време на филмот.\n\nОд свежо подготвени пуканки и слатки грицки до безалкохолни и освежителни пијалаци, има нешто за секоја филмска вечер.\n\nШто нудиме:\n• Свежо подготвени пуканки\n• Безалкохолни и освежителни пијалаци\n• Слатки и солени грицки\n• Комбинирани менија за лесно нарачување\n• Брза услуга пред проекцијата\n• Практичен штанд за храна и пијалаци",
        ["Experience movies the way they were meant to be seen. Motion combines crystal-clear digital projection, immersive surround sound, and comfortable seating to bring every scene to life.\n\nOur modern cinema halls are designed to provide excellent visibility and sound from every seat, whether you're watching the latest blockbuster, an animated adventure, or a timeless classic. Sit back, relax, and enjoy an unforgettable big-screen experience.\n\nService Highlights:\n• High-quality digital projection\n• Immersive surround sound\n• Comfortable cinema seating\n• Modern, climate-controlled halls\n• Carefully selected latest releases\n• Easy online ticket reservations"] = "Доживејте ги филмовите онака како што се замислени. Motion спојува кристално јасна дигитална проекција, опкружувачки звук и удобни седишта за секоја сцена да оживее.\n\nНашите модерни киносали се дизајнирани да обезбедат одлична видливост и звук од секое седиште, без разлика дали го гледате најновиот блокбастер, анимирана авантура или безвременска класика. Сместете се удобно, опуштете се и уживајте во незаборавно доживување на големото платно.\n\nШто нудиме:\n• Висококвалитетна дигитална проекција\n• Опкружувачки звук\n• Удобни киноседишта\n• Модерни, климатизирани сали\n• Внимателно избрани најнови филмови\n• Лесна онлајн резервација на билети",
    };

    private static string? Fill(string original, string? translated) =>
        string.IsNullOrWhiteSpace(translated)
            ? Translations.GetValueOrDefault(original.Replace("\r\n", "\n"))
            : translated;

    public static async Task ApplyAsync(ApplicationDbContext context)
    {
        foreach (var movie in await context.Movies.ToListAsync())
            movie.DescriptionMk = Fill(movie.Description, movie.DescriptionMk);
        foreach (var news in await context.News.ToListAsync())
        {
            news.TitleMk = Fill(news.Title, news.TitleMk);
            news.SummaryMk = Fill(news.Summary, news.SummaryMk);
            news.ContentMk = Fill(news.Content, news.ContentMk);
        }
        foreach (var service in await context.Services.ToListAsync())
        {
            service.NameMk = Fill(service.Name, service.NameMk);
            service.DescriptionMk = Fill(service.Description, service.DescriptionMk);
        }
        if (context.ChangeTracker.HasChanges())
            await context.SaveChangesAsync();
    }
}
