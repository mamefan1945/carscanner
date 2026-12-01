package defpackage;

import androidx.window.extensions.core.util.function.Function;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lp1 extends tq0 implements Function0 {
    public final /* synthetic */ qp1 b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public lp1(qp1 qp1Var) {
        super(0);
        this.b = qp1Var;
    }

    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() {
        qp1 qp1Var = this.b;
        return Boolean.valueOf(b2.C(qp1Var.b().getMethod("setSplitAttributesCalculator", Function.class), yj1.INSTANCE) && b2.B(qp1Var.b().getMethod("clearSplitAttributesCalculator", null)));
    }
}
