package defpackage;

import com.bumptech.glide.manager.e;
import com.bumptech.glide.manager.f;
import com.bumptech.glide.util.Util;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wv1 implements Runnable {
    public final /* synthetic */ boolean a;
    public final /* synthetic */ e b;

    public wv1(e eVar, boolean z) {
        this.b = eVar;
        this.a = z;
    }

    @Override // java.lang.Runnable
    public final void run() {
        Util.assertMainThread();
        f fVar = this.b.a;
        boolean z = fVar.a;
        boolean z2 = this.a;
        fVar.a = z2;
        if (z != z2) {
            fVar.b.a(z2);
        }
    }
}
