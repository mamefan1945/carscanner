package defpackage;

import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.h;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class jl extends il {
    public jl(Flow flow, CoroutineContext coroutineContext, int i, ch chVar, int i2) {
        super(flow, (i2 & 2) != 0 ? h.INSTANCE : coroutineContext, (i2 & 4) != 0 ? -3 : i, (i2 & 8) != 0 ? ch.SUSPEND : chVar);
    }

    @Override // defpackage.fl
    public final fl c(CoroutineContext coroutineContext, int i, ch chVar) {
        return new jl(this.flow, coroutineContext, i, chVar);
    }
}
