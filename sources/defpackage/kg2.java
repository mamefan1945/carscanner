package defpackage;

import androidx.work.impl.constraints.ConstraintsState;
import kotlin.jvm.functions.Function0;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class kg2 implements Function0 {
    public final /* synthetic */ Flow[] a;

    public kg2(Flow[] flowArr) {
        this.a = flowArr;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() {
        return new ConstraintsState[this.a.length];
    }
}
