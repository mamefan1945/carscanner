package defpackage;

import kotlin.jvm.functions.Function0;
import kotlin.reflect.KCallable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final /* synthetic */ class ut0 extends de1 implements Function0 {
    @Override // defpackage.ui
    public final KCallable d() {
        pj1.a.getClass();
        return this;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() {
        return this.receiver.getClass().getSimpleName();
    }
}
