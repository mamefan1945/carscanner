package defpackage;

import java.util.Iterator;
import java.util.regex.Matcher;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zv0 extends j {
    public final /* synthetic */ ao a;

    public zv0(ao aoVar) {
        this.a = aoVar;
    }

    @Override // defpackage.j, java.util.Collection, java.util.List
    public final /* bridge */ boolean contains(Object obj) {
        if (obj == null ? true : obj instanceof yv0) {
            return super.contains((yv0) obj);
        }
        return false;
    }

    @Override // defpackage.j
    public final int d() {
        return ((Matcher) this.a.b).groupCount() + 1;
    }

    public final yv0 e(int i) {
        Matcher matcher = (Matcher) this.a.b;
        dm0 dm0VarL = wm3.l(matcher.start(i), matcher.end(i));
        if (dm0VarL.a < 0) {
            return null;
        }
        String strGroup = matcher.group(i);
        strGroup.getClass();
        return new yv0(strGroup, dm0VarL);
    }

    @Override // defpackage.j, java.util.Collection
    public final boolean isEmpty() {
        return false;
    }

    @Override // java.util.Collection, java.lang.Iterable
    public final Iterator iterator() {
        return new r42(new a12(new cp(new dm0(0, d() - 1, 1), (byte) 0), new i(this, (byte) 3), (byte) 1));
    }
}
