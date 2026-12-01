package defpackage;

import androidx.work.WorkInfo;
import androidx.work.impl.constraints.ConstraintsState;
import androidx.work.impl.model.WorkSpec;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;
import kotlin.coroutines.Continuation;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wr implements FlowCollector {
    public final /* synthetic */ byte a;
    public final /* synthetic */ FlowCollector b;

    public /* synthetic */ wr(FlowCollector flowCollector, byte b) {
        this.a = b;
        this.b = flowCollector;
    }

    /* JADX WARN: Code duplicated, block: B:28:0x0064  */
    /* JADX WARN: Code duplicated, block: B:48:0x00c1  */
    /* JADX WARN: Code duplicated, block: B:9:0x001e  */
    @Override // kotlinx.coroutines.flow.FlowCollector
    public final Object emit(Object obj, Continuation continuation) {
        vr vrVar;
        eh2 eh2Var;
        gh2 gh2Var;
        byte b = this.a;
        FlowCollector flowCollector = this.b;
        switch (b) {
            case 0:
                if (continuation instanceof vr) {
                    vrVar = (vr) continuation;
                    int i = vrVar.e;
                    if ((i & Integer.MIN_VALUE) != 0) {
                        vrVar.e = i - Integer.MIN_VALUE;
                    } else {
                        vrVar = new vr(this, continuation);
                    }
                } else {
                    vrVar = new vr(this, continuation);
                }
                Object obj2 = vrVar.d;
                qt qtVar = qt.COROUTINE_SUSPENDED;
                int i2 = vrVar.e;
                if (i2 == 0) {
                    d72.y(obj2);
                    if (obj instanceof ConstraintsState.ConstraintsNotMet) {
                        vrVar.e = 1;
                        if (flowCollector.emit(obj, vrVar) == qtVar) {
                            return qtVar;
                        }
                    }
                } else {
                    if (i2 != 1) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj2);
                }
                return w82.INSTANCE;
            case 1:
                if (continuation instanceof eh2) {
                    eh2Var = (eh2) continuation;
                    int i3 = eh2Var.e;
                    if ((i3 & Integer.MIN_VALUE) != 0) {
                        eh2Var.e = i3 - Integer.MIN_VALUE;
                    } else {
                        eh2Var = new eh2(this, continuation);
                    }
                } else {
                    eh2Var = new eh2(this, continuation);
                }
                Object obj3 = eh2Var.d;
                qt qtVar2 = qt.COROUTINE_SUSPENDED;
                int i4 = eh2Var.e;
                if (i4 == 0) {
                    d72.y(obj3);
                    List list = (List) obj;
                    ArrayList arrayList = new ArrayList(wo.z(list, 10));
                    Iterator it = list.iterator();
                    while (it.hasNext()) {
                        arrayList.add(((WorkSpec.WorkInfoPojo) it.next()).toWorkInfo());
                    }
                    eh2Var.e = 1;
                    if (flowCollector.emit(arrayList, eh2Var) == qtVar2) {
                        return qtVar2;
                    }
                } else {
                    if (i4 != 1) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj3);
                }
                return w82.INSTANCE;
            default:
                if (continuation instanceof gh2) {
                    gh2Var = (gh2) continuation;
                    int i5 = gh2Var.e;
                    if ((i5 & Integer.MIN_VALUE) != 0) {
                        gh2Var.e = i5 - Integer.MIN_VALUE;
                    } else {
                        gh2Var = new gh2(this, continuation);
                    }
                } else {
                    gh2Var = new gh2(this, continuation);
                }
                Object obj4 = gh2Var.d;
                qt qtVar3 = qt.COROUTINE_SUSPENDED;
                int i6 = gh2Var.e;
                if (i6 == 0) {
                    d72.y(obj4);
                    WorkSpec.WorkInfoPojo workInfoPojo = (WorkSpec.WorkInfoPojo) uo.H((List) obj);
                    WorkInfo workInfo = workInfoPojo != null ? workInfoPojo.toWorkInfo() : null;
                    gh2Var.e = 1;
                    if (flowCollector.emit(workInfo, gh2Var) == qtVar3) {
                        return qtVar3;
                    }
                } else {
                    if (i6 != 1) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj4);
                }
                return w82.INSTANCE;
        }
    }
}
