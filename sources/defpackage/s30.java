package defpackage;

import android.content.Context;
import android.view.WindowMetrics;
import androidx.window.embedding.SplitRule;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s30 extends tq0 implements Function1 {
    public final /* synthetic */ SplitRule b;
    public final /* synthetic */ Context c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public s30(SplitRule splitRule, Context context) {
        super(1);
        this.b = splitRule;
        this.c = context;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        WindowMetrics windowMetricsL = u0.l(obj);
        windowMetricsL.getClass();
        return Boolean.valueOf(this.b.a(this.c, windowMetricsL));
    }
}
