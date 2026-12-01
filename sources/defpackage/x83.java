package defpackage;

import java.util.Set;
import java.util.function.BiFunction;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class x83 implements BiFunction {
    @Override // java.util.function.BiFunction
    public final Object apply(Object obj, Object obj2) {
        Integer num = (Integer) obj2;
        Set set = s93.zza;
        return Integer.valueOf(num != null ? 1 + num.intValue() : 1);
    }
}
