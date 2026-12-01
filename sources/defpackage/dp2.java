package defpackage;

import android.app.Application;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dp2 implements yl3 {
    public final aw a;
    public final xl3 b;
    public final xl3 c;

    public dp2(aw awVar, xl3 xl3Var, xl3 xl3Var2) {
        this.a = awVar;
        this.b = xl3Var;
        this.c = xl3Var2;
    }

    @Override // defpackage.yl3
    /* JADX INFO: renamed from: a, reason: merged with bridge method [inline-methods] */
    public final vn zzb() {
        Application application = (Application) this.a.a;
        hp2 hp2Var = (hp2) this.b.zzb();
        qg3 qg3Var = (qg3) this.c.zzb();
        Executor executor = w33.zzb;
        gw.v(executor);
        return new vn(application, hp2Var, qg3Var, executor, (byte) 5);
    }
}
