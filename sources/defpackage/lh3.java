package defpackage;

import android.app.Application;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lh3 implements yl3 {
    public final /* synthetic */ byte a;
    public final aw b;
    public final xl3 c;

    public /* synthetic */ lh3(aw awVar, xl3 xl3Var, byte b) {
        this.a = b;
        this.b = awVar;
        this.c = xl3Var;
    }

    public zh3 a() {
        return new zh3((Application) this.b.a, (hp2) this.c.zzb());
    }

    @Override // defpackage.yl3
    public final Object zzb() {
        switch (this.a) {
            case 0:
                return new qg3((Application) this.b.a, (oo2) this.c.zzb());
            default:
                return a();
        }
    }
}
