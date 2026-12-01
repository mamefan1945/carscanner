package androidx.annotation.experimental;

import defpackage.g60;
import java.lang.annotation.ElementType;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.lang.annotation.Target;
import kotlin.enums.EnumEntries;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Target({ElementType.ANNOTATION_TYPE})
@Retention(RetentionPolicy.CLASS)
public @interface Experimental {

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Level {
        public static final Level ERROR;
        public static final Level WARNING;
        public static final /* synthetic */ Level[] a;
        public static final /* synthetic */ g60 b;

        static {
            Level level = new Level("WARNING", 0);
            WARNING = level;
            Level level2 = new Level("ERROR", 1);
            ERROR = level2;
            Level[] levelArr = {level, level2};
            a = levelArr;
            b = new g60(levelArr);
        }

        public static EnumEntries<Level> getEntries() {
            return b;
        }

        public static Level valueOf(String str) {
            return (Level) Enum.valueOf(Level.class, str);
        }

        public static Level[] values() {
            return (Level[]) a.clone();
        }
    }
}
