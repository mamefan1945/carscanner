package defpackage;

import android.app.Application;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vo2 implements yl3 {
    public final /* synthetic */ byte a;
    public final aw b;

    public /* synthetic */ vo2(aw awVar, byte b) {
        this.a = b;
        this.b = awVar;
    }

    @Override // defpackage.yl3
    public final Object zzb() {
        byte b = this.a;
        aw awVar = this.b;
        switch (b) {
            case 0:
                return new oo2((Application) awVar.a);
            case 1:
                return new hp2((Application) awVar.a);
            default:
                return new f23((Application) awVar.a);
        }
    }
}
