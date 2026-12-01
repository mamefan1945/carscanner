package androidx.core.os;

import android.os.Build;
import android.os.LocaleList;
import defpackage.b2;
import defpackage.d1;
import defpackage.jj0;
import defpackage.jj1;
import defpackage.mp0;
import defpackage.qt0;
import defpackage.rt0;
import defpackage.st0;
import defpackage.tt0;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LocaleListCompat {
    public static final LocaleListCompat b = create(new Locale[0]);
    public final st0 a;

    public LocaleListCompat(st0 st0Var) {
        this.a = st0Var;
    }

    public static Locale a(String str) {
        if (str.contains("-")) {
            String[] strArrSplit = str.split("-", -1);
            if (strArrSplit.length > 2) {
                return new Locale(strArrSplit[0], strArrSplit[1], strArrSplit[2]);
            }
            if (strArrSplit.length > 1) {
                return new Locale(strArrSplit[0], strArrSplit[1]);
            }
            if (strArrSplit.length == 1) {
                return new Locale(strArrSplit[0]);
            }
        } else {
            if (!str.contains("_")) {
                return new Locale(str);
            }
            String[] strArrSplit2 = str.split("_", -1);
            if (strArrSplit2.length > 2) {
                return new Locale(strArrSplit2[0], strArrSplit2[1], strArrSplit2[2]);
            }
            if (strArrSplit2.length > 1) {
                return new Locale(strArrSplit2[0], strArrSplit2[1]);
            }
            if (strArrSplit2.length == 1) {
                return new Locale(strArrSplit2[0]);
            }
        }
        jj1.h(b2.q("Can not parse language tag: [", str, "]"));
        return null;
    }

    public static LocaleListCompat create(Locale... localeArr) {
        return Build.VERSION.SDK_INT >= 24 ? wrap(d1.f(localeArr)) : new LocaleListCompat(new rt0(localeArr));
    }

    public static LocaleListCompat forLanguageTags(String str) {
        if (str == null || str.isEmpty()) {
            return getEmptyLocaleList();
        }
        String[] strArrSplit = str.split(",", -1);
        int length = strArrSplit.length;
        Locale[] localeArr = new Locale[length];
        for (int i = 0; i < length; i++) {
            localeArr[i] = Locale.forLanguageTag(strArrSplit[i]);
        }
        return create(localeArr);
    }

    public static LocaleListCompat getAdjustedDefault() {
        return Build.VERSION.SDK_INT >= 24 ? wrap(d1.h()) : create(Locale.getDefault());
    }

    public static LocaleListCompat getDefault() {
        return Build.VERSION.SDK_INT >= 24 ? wrap(d1.l()) : create(Locale.getDefault());
    }

    public static LocaleListCompat getEmptyLocaleList() {
        return b;
    }

    public static boolean matchesLanguageAndScript(Locale locale, Locale locale2) {
        if (Build.VERSION.SDK_INT >= 33) {
            return LocaleList.matchesLanguageAndScript(locale, locale2);
        }
        Locale[] localeArr = qt0.a;
        if (locale.equals(locale2)) {
            return true;
        }
        if (locale.getLanguage().equals(locale2.getLanguage())) {
            for (Locale locale3 : qt0.a) {
                if (!locale3.equals(locale)) {
                }
            }
            for (Locale locale4 : qt0.a) {
                if (!locale4.equals(locale2)) {
                }
            }
            String strA = jj0.a(locale);
            if (!strA.isEmpty()) {
                return strA.equals(jj0.a(locale2));
            }
            String country = locale.getCountry();
            if (country.isEmpty() || country.equals(locale2.getCountry())) {
                return true;
            }
        }
        return false;
    }

    public static LocaleListCompat wrap(LocaleList localeList) {
        return new LocaleListCompat(new tt0(localeList));
    }

    public final boolean equals(Object obj) {
        if (obj instanceof LocaleListCompat) {
            return this.a.equals(((LocaleListCompat) obj).a);
        }
        return false;
    }

    public Locale get(int i) {
        return this.a.get(i);
    }

    public Locale getFirstMatch(String[] strArr) {
        return this.a.d(strArr);
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    public int indexOf(Locale locale) {
        return this.a.a(locale);
    }

    public boolean isEmpty() {
        return this.a.isEmpty();
    }

    public int size() {
        return this.a.size();
    }

    public String toLanguageTags() {
        return this.a.b();
    }

    public final String toString() {
        return this.a.toString();
    }

    public Object unwrap() {
        return this.a.c();
    }

    @Deprecated
    public static LocaleListCompat wrap(Object obj) {
        return wrap(mp0.g(obj));
    }
}
