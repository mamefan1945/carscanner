package defpackage;

import kotlin.coroutines.CoroutineContext;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.SharedFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class ju1 {
    public static final i02 NO_VALUE = new i02("NO_VALUE");

    public static final iu1 a(int i, ch chVar) {
        if (i < 0) {
            p5.i(b2.j(i, "replay cannot be negative, but was "));
            return null;
        }
        if (i > 0 || chVar == ch.SUSPEND) {
            return new iu1(i, i < 0 ? Integer.MAX_VALUE : i, chVar);
        }
        throw new IllegalArgumentException(("replay or extraBufferCapacity must be positive with non-default onBufferOverflow strategy " + chVar).toString());
    }

    public static final Flow b(SharedFlow sharedFlow, CoroutineContext coroutineContext, int i, ch chVar) {
        return ((i == 0 || i == -3) && chVar == ch.SUSPEND) ? sharedFlow : new jl(sharedFlow, coroutineContext, i, chVar);
    }

    public static final void c(Object[] objArr, long j, Object obj) {
        objArr[((int) j) & (objArr.length - 1)] = obj;
    }
}
