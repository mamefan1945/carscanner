package defpackage;

import androidx.core.os.LocaleListCompat;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rt0 implements st0 {
    public static final Locale[] c = new Locale[0];
    public static final Locale d = new Locale("en", "XA");
    public static final Locale e = new Locale("ar", "XB");
    public final Locale[] a;
    public final String b;

    static {
        LocaleListCompat.a("en-Latn");
    }

    public rt0(Locale... localeArr) {
        if (localeArr.length == 0) {
            this.a = c;
            this.b = "";
            return;
        }
        ArrayList arrayList = new ArrayList();
        HashSet hashSet = new HashSet();
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < localeArr.length; i++) {
            Locale locale = localeArr[i];
            if (locale == null) {
                cs.h(b2.k(i, "list[", "] is null"));
                throw null;
            }
            if (!hashSet.contains(locale)) {
                Locale locale2 = (Locale) locale.clone();
                arrayList.add(locale2);
                sb.append(locale2.getLanguage());
                String country = locale2.getCountry();
                if (country != null && !country.isEmpty()) {
                    sb.append('-');
                    sb.append(locale2.getCountry());
                }
                if (i < localeArr.length - 1) {
                    sb.append(',');
                }
                hashSet.add(locale2);
            }
        }
        this.a = (Locale[]) arrayList.toArray(new Locale[0]);
        this.b = sb.toString();
    }

    @Override // defpackage.st0
    public final int a(Locale locale) {
        int i = 0;
        while (true) {
            Locale[] localeArr = this.a;
            if (i >= localeArr.length) {
                return -1;
            }
            if (localeArr[i].equals(locale)) {
                return i;
            }
            i++;
        }
    }

    @Override // defpackage.st0
    public final String b() {
        return this.b;
    }

    @Override // defpackage.st0
    public final Object c() {
        return null;
    }

    /* JADX WARN: Code duplicated, block: B:16:0x0038  */
    /* JADX WARN: Code duplicated, block: B:19:0x0049  */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r7v6 */
    /* JADX WARN: Type inference failed for: r7v7 */
    /* JADX WARN: Type inference failed for: r7v8 */
    /* JADX WARN: Type inference failed for: r7v9 */
    @Override // defpackage.st0
    public final Locale d(String[] strArr) {
        ?? Equals;
        List listAsList = Arrays.asList(strArr);
        Locale[] localeArr = this.a;
        int i = 0;
        if (localeArr.length != 1) {
            if (localeArr.length == 0) {
                i = -1;
            } else {
                Iterator it = listAsList.iterator();
                int i2 = Integer.MAX_VALUE;
                while (it.hasNext()) {
                    Locale localeA = LocaleListCompat.a((String) it.next());
                    int i3 = 0;
                    while (true) {
                        if (i3 >= localeArr.length) {
                            i3 = Integer.MAX_VALUE;
                            break;
                        }
                        Locale locale = localeArr[i3];
                        if (localeA.equals(locale)) {
                            Equals = 1;
                        } else if (localeA.getLanguage().equals(locale.getLanguage())) {
                            Locale locale2 = d;
                            if (locale2.equals(localeA)) {
                                Equals = 0;
                            } else {
                                Locale locale3 = e;
                                if (locale3.equals(localeA) || locale2.equals(locale) || locale3.equals(locale)) {
                                    Equals = 0;
                                } else {
                                    String script = localeA.getScript();
                                    if (script.isEmpty()) {
                                        script = "";
                                    }
                                    if (script.isEmpty()) {
                                        String country = localeA.getCountry();
                                        if (country.isEmpty() || country.equals(locale.getCountry())) {
                                            Equals = 1;
                                        } else {
                                            Equals = 0;
                                        }
                                    } else {
                                        String script2 = locale.getScript();
                                        Equals = script.equals(script2.isEmpty() ? "" : script2);
                                    }
                                }
                            }
                        } else {
                            Equals = 0;
                        }
                        if (Equals > 0) {
                            break;
                        }
                        i3++;
                    }
                    if (i3 != 0) {
                        if (i3 < i2) {
                            i2 = i3;
                        }
                    }
                }
                if (i2 != Integer.MAX_VALUE) {
                    i = i2;
                }
            }
        }
        if (i == -1) {
            return null;
        }
        return localeArr[i];
    }

    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (!(obj instanceof rt0)) {
            return false;
        }
        Locale[] localeArr = ((rt0) obj).a;
        Locale[] localeArr2 = this.a;
        if (localeArr2.length != localeArr.length) {
            return false;
        }
        for (int i = 0; i < localeArr2.length; i++) {
            if (!localeArr2[i].equals(localeArr[i])) {
                return false;
            }
        }
        return true;
    }

    @Override // defpackage.st0
    public final Locale get(int i) {
        if (i < 0) {
            return null;
        }
        Locale[] localeArr = this.a;
        if (i < localeArr.length) {
            return localeArr[i];
        }
        return null;
    }

    public final int hashCode() {
        int iHashCode = 1;
        for (Locale locale : this.a) {
            iHashCode = (iHashCode * 31) + locale.hashCode();
        }
        return iHashCode;
    }

    @Override // defpackage.st0
    public final boolean isEmpty() {
        return this.a.length == 0;
    }

    @Override // defpackage.st0
    public final int size() {
        return this.a.length;
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("[");
        int i = 0;
        while (true) {
            Locale[] localeArr = this.a;
            if (i >= localeArr.length) {
                sb.append("]");
                return sb.toString();
            }
            sb.append(localeArr[i]);
            if (i < localeArr.length - 1) {
                sb.append(',');
            }
            i++;
        }
    }
}
