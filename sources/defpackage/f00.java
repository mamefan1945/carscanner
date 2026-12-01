package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class f00 implements Flow {
    public final Flow a;
    public final Function2<Object, Object, Boolean> areEquivalent;
    public final Function1<Object, Object> keySelector;

    public f00(Flow flow) {
        v2 v2Var = ah2.a;
        ip ipVar = ah2.b;
        this.a = flow;
        this.keySelector = v2Var;
        this.areEquivalent = ipVar;
    }

    @Override // kotlinx.coroutines.flow.Flow
    public final Object collect(FlowCollector flowCollector, Continuation continuation) {
        oj1 oj1Var = new oj1();
        oj1Var.element = e81.NULL;
        Object objCollect = this.a.collect(new e00(this, oj1Var, flowCollector), continuation);
        return objCollect == qt.COROUTINE_SUSPENDED ? objCollect : w82.INSTANCE;
    }
}
