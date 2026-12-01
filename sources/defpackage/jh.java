package defpackage;

import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final /* synthetic */ class jh extends of0 implements Function2 {
    public static final jh INSTANCE = new jh(2, kh.class, "createSegment", "createSegment(JLkotlinx/coroutines/channels/ChannelSegment;)Lkotlinx/coroutines/channels/ChannelSegment;", 1);

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        long jLongValue = ((Number) obj).longValue();
        pl plVar = (pl) obj2;
        pl plVar2 = kh.a;
        ih ihVar = plVar.f;
        ihVar.getClass();
        return new pl(jLongValue, plVar, ihVar, 0);
    }
}
