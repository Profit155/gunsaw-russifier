<div align="center">

# Gunsaw — русификатор

Неофициальный перевод демоверсии [Gunsaw](https://orsonik.itch.io/gunsaw-demo) от Orsoniks на русский язык.

[![Версия](https://img.shields.io/github/v/release/Profit155/gunsaw-russifier?label=версия&color=2ea44f)](https://github.com/Profit155/gunsaw-russifier/releases/latest)
[![Скачиваний](https://img.shields.io/github/downloads/Profit155/gunsaw-russifier/total?label=скачиваний&color=blue)](https://github.com/Profit155/gunsaw-russifier/releases)
![Платформа](https://img.shields.io/badge/платформа-Windows-555)

**[Скачать русификатор](https://github.com/Profit155/gunsaw-russifier/releases/latest) · [Скачать игру](https://orsonik.itch.io/gunsaw-demo)**

<br>

<img src="assets/media/01-menu.jpg" width="80%" alt="Главное меню Gunsaw на русском">

</div>

## О переводе

Я перевёл весь текст в демке, включая реплики врагов, их имена и названия оружия. Для оригинальных шрифтов сделал кириллические версии, чтобы по возможности сохранить оформление игры.

Перевод работает без интернета. Всё необходимое уже есть в архиве.

## Что переведено

- Главное меню и игровой интерфейс
- Все разделы настроек
- Сюжет и диалоги
- Советы и подсказки
- Имена и реплики врагов
- Названия оружия

## Скриншоты

<div align="center">
<table>
  <tr>
    <td width="50%"><img src="assets/media/02-settings.jpg" width="100%" alt="Настройки на русском"><br><sub>Настройки</sub></td>
    <td width="50%"><img src="assets/media/03-gameplay.jpg" width="100%" alt="Игровой интерфейс"><br><sub>Игровой интерфейс</sub></td>
  </tr>
  <tr>
    <td width="50%"><img src="assets/media/05-dialogue.png" width="100%" alt="Реплика врага на русском"><br><sub>Реплики врагов</sub></td>
    <td width="50%"><img src="assets/media/04-disclaimer.jpg" width="100%" alt="Предупреждение и совет дня"><br><sub>Предупреждение и совет дня</sub></td>
  </tr>
</table>
</div>

## Реплики врагов

В оригинале у каждого вида врагов свой шрифт. Например, у Розы реплики написаны в стиле граффити, а у робота — пиксельным шрифтом. В переводе я постарался сохранить эту особенность.

<div align="center">

<img src="assets/media/roza.gif" width="70%" alt="Роза"><br><sub>Роза</sub>

<br><br>

<img src="assets/media/expie.gif" width="70%" alt="Эксперимент"><br><sub>Эксперимент</sub>

<br><br>

<img src="assets/media/abomination.gif" width="70%" alt="Абоминация"><br><sub>Абоминация</sub>

<br><br>

<img src="assets/media/action.gif" width="70%" alt="Геймплей с русификатором"><br><sub>Геймплей с русификатором</sub>

</div>

## Установка

1. Скачайте архив `Gunsaw-Russifier-vX.X.X.zip` со страницы [последнего релиза](https://github.com/Profit155/gunsaw-russifier/releases/latest).
2. Распакуйте содержимое архива в папку, где находится `Gunsaw.exe`. Если предлагает заменить файлы, соглашайтесь.
3. Запустите игру.

При первом запуске игра может загружаться около минуты из-за инициализации BepInEx.

## Возможные проблемы

| Проблема | Решение |
|---|---|
| Игра осталась на английском | Убедитесь, что файл `winhttp.dll` и папка `BepInEx` находятся рядом с `Gunsaw.exe`. |
| Чёрный экран при первом запуске | Подождите около минуты, пока загрузится BepInEx. |
| Антивирус обнаружил угрозу в `winhttp.dll` | Этот файл входит в состав загрузчика BepInEx. Проверьте источник архива и сам файл, прежде чем разрешать его запуск. |
| Вместо русских букв отображаются квадраты | Обновите русификатор: до версии 0.1.5 шрифты не загружались, если в пути к игре были русские буквы. Если не помогло, проверьте, есть ли папка `fonts` рядом с `Gunsaw.exe`. |
| Вместо меню белые прямоугольники | Скачайте [игру](https://orsonik.itch.io/gunsaw-demo) заново, распакуйте в пустую папку и установите последнюю версию русификатора. |
| Рядом с `Gunsaw.exe` появляются файлы `preloader_*.log` | Не запустился BepInEx. Распакуйте игру и русификатор в новую папку, например `C:\Games\Gunsaw`. Если не помогло, приложите этот файл к [Issue](https://github.com/Profit155/gunsaw-russifier/issues/new): в нём указана причина. |

## Ошибки в переводе

Если заметили опечатку, странный перевод, непереведённый текст или текст, который не помещается в интерфейс, напишите об этом в [Issues](https://github.com/Profit155/gunsaw-russifier/issues/new).

По возможности приложите скриншот, чтобы было проще найти проблемную строку.

## Удаление

Удалите файлы `winhttp.dll` и `doorstop_config.ini` и папки `BepInEx` и `fonts` из папки игры.

Если раньше стояла версия 0.1.4 или старше, верните ещё и `Gunsaw_Data/resources.assets` из архива с игрой: старые версии заменяли этот файл.

<details>
<summary><b>Для разработчиков</b></summary>

## Структура репозитория

- `src/GunsawRusFonts/` — плагин для BepInEx. Создаёт кириллические шрифты TextMeshPro из `.ttf` во время работы игры и корректирует расположение русского текста в интерфейсе через `LayoutService`. Перепаковывать игровые шрифты не требуется.
- `translations/ru/Text/` — файлы перевода для XUnity AutoTranslator. В `ui_*.txt` хранится перевод интерфейса, в `chatter_*.txt` — реплики врагов. Здесь же находятся регулярные выражения и правила предварительной и последующей обработки текста.
- `translations/ru/names.txt` — имена врагов. Плагин подставляет их вместо списка из игры.
- `fonts/` — кириллические шрифты, их метрики, таблица соответствия оригинальным шрифтам (`font_map.txt`) и правила вёрстки (`layout_rules.txt`).
- `tools/` — скрипты на Python для извлечения текста из игровых файлов, сборки переводов и работы с именами и репликами врагов.

## Сборка плагина

```sh
dotnet build src/GunsawRusFonts/GunsawRusFonts.csproj -c Release
```

## Ручная установка

Предварительно установите BepInEx и XUnity AutoTranslator.

| Файл или папка | Куда скопировать |
|---|---|
| `GunsawRusFonts.dll` | `BepInEx/plugins/GunsawRusFonts/` |
| `fonts/` | В папку с `Gunsaw.exe` |
| `translations/ru/Text/*.txt` | `BepInEx/Translation/ru/Text/` |
| `translations/ru/names.txt` | `BepInEx/Translation/ru/` |

В настройках XUnity AutoTranslator укажите `Language=ru` и оставьте параметр `Endpoint` пустым. В таком случае будут использоваться только локальные файлы перевода.

Пример конфигурации находится в `translations/config/AutoTranslatorConfig.ini`.

</details>
