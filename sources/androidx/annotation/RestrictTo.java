package androidx.annotation;

import defpackage.g60;
import java.lang.annotation.Documented;
import java.lang.annotation.ElementType;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.lang.annotation.Target;
import kotlin.enums.EnumEntries;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Target({ElementType.ANNOTATION_TYPE, ElementType.TYPE, ElementType.METHOD, ElementType.CONSTRUCTOR, ElementType.FIELD, ElementType.PACKAGE})
@Documented
@Retention(RetentionPolicy.CLASS)
public @interface RestrictTo {

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Scope {
        public static final Scope GROUP_ID;
        public static final Scope LIBRARY;
        public static final Scope LIBRARY_GROUP;
        public static final Scope LIBRARY_GROUP_PREFIX;
        public static final Scope SUBCLASSES;
        public static final Scope TESTS;
        public static final /* synthetic */ Scope[] a;
        public static final /* synthetic */ g60 b;

        static {
            Scope scope = new Scope("LIBRARY", 0);
            LIBRARY = scope;
            Scope scope2 = new Scope("LIBRARY_GROUP", 1);
            LIBRARY_GROUP = scope2;
            Scope scope3 = new Scope("LIBRARY_GROUP_PREFIX", 2);
            LIBRARY_GROUP_PREFIX = scope3;
            Scope scope4 = new Scope("GROUP_ID", 3);
            GROUP_ID = scope4;
            Scope scope5 = new Scope("TESTS", 4);
            TESTS = scope5;
            Scope scope6 = new Scope("SUBCLASSES", 5);
            SUBCLASSES = scope6;
            Scope[] scopeArr = {scope, scope2, scope3, scope4, scope5, scope6};
            a = scopeArr;
            b = new g60(scopeArr);
        }

        public static EnumEntries<Scope> getEntries() {
            return b;
        }

        public static Scope valueOf(String str) {
            return (Scope) Enum.valueOf(Scope.class, str);
        }

        public static Scope[] values() {
            return (Scope[]) a.clone();
        }
    }
}
