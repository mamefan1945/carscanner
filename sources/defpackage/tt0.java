package defpackage;

import android.os.LocaleList;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tt0 implements st0 {
    public final LocaleList a;

    public tt0(Object obj) {
        this.a = mp0.g(obj);
    }

    @Override // defpackage.st0
    public final int a(Locale locale) {
        return this.a.indexOf(locale);
    }

    @Override // defpackage.st0
    public final String b() {
        return this.a.toLanguageTags();
    }

    @Override // defpackage.st0
    public final Object c() {
        return this.a;
    }

    @Override // defpackage.st0
    public final Locale d(String[] strArr) {
        return this.a.getFirstMatch(strArr);
    }

    public final boolean equals(Object obj) {
        return this.a.equals(((st0) obj).c());
    }

    @Override // defpackage.st0
    public final Locale get(int i) {
        return this.a.get(i);
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    @Override // defpackage.st0
    public final boolean isEmpty() {
        return this.a.isEmpty();
    }

    @Override // defpackage.st0
    public final int size() {
        return this.a.size();
    }

    public final String toString() {
        return this.a.toString();
    }
}
