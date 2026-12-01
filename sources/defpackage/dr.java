package defpackage;

import androidx.sqlite.SQLiteStatement;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dr extends vu0 {
    public final /* synthetic */ er g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public dr(er erVar, int i) {
        super(i);
        this.g = erVar;
    }

    @Override // defpackage.vu0
    public final Object a(Object obj) {
        return this.g.a.prepare((String) obj);
    }

    @Override // defpackage.vu0
    public final void b(Object obj, Object obj2, Object obj3) throws Exception {
        ((SQLiteStatement) obj2).close();
    }
}
