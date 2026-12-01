package defpackage;

import androidx.room.RoomDatabase;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bb0 implements Flow {
    public final /* synthetic */ Flow a;
    public final /* synthetic */ RoomDatabase b;
    public final /* synthetic */ boolean c;
    public final /* synthetic */ Function1 d;

    public bb0(Flow flow, RoomDatabase roomDatabase, boolean z, Function1 function1) {
        this.a = flow;
        this.b = roomDatabase;
        this.c = z;
        this.d = function1;
    }

    @Override // kotlinx.coroutines.flow.Flow
    public final Object collect(FlowCollector flowCollector, Continuation continuation) {
        Object objCollect = this.a.collect(new ab0(flowCollector, this.b, this.c, this.d), continuation);
        return objCollect == qt.COROUTINE_SUSPENDED ? objCollect : w82.INSTANCE;
    }
}
