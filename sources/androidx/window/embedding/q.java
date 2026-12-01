package androidx.window.embedding;

import defpackage.nb;
import defpackage.qf;
import defpackage.tq0;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q extends tq0 implements Function1 {
    public final /* synthetic */ float b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public q(float f) {
        super(1);
        this.b = f;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        ((Number) obj).floatValue();
        float f = this.b;
        double d = f;
        boolean z = false;
        if (0.0d <= d && d <= 1.0d && nb.G(new Float[]{Float.valueOf(qf.HUE_RED), Float.valueOf(1.0f)}, Float.valueOf(f)) < 0) {
            z = true;
        }
        return Boolean.valueOf(z);
    }
}
