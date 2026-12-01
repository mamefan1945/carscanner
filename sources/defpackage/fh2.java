package defpackage;

import kotlin.coroutines.Continuation;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fh2 implements Flow {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Flow b;

    public /* synthetic */ fh2(Flow flow, byte b) {
        this.a = b;
        this.b = flow;
    }

    @Override // kotlinx.coroutines.flow.Flow
    public final Object collect(FlowCollector flowCollector, Continuation continuation) {
        switch (this.a) {
            case 0:
                Object objCollect = this.b.collect(new wr(flowCollector, (byte) 1), continuation);
                return objCollect == qt.COROUTINE_SUSPENDED ? objCollect : w82.INSTANCE;
            default:
                Object objCollect2 = this.b.collect(new wr(flowCollector, (byte) 2), continuation);
                return objCollect2 == qt.COROUTINE_SUSPENDED ? objCollect2 : w82.INSTANCE;
        }
    }
}
