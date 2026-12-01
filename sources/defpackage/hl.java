package defpackage;

import android.app.Activity;
import androidx.lifecycle.LiveDataScope;
import androidx.room.RoomDatabase;
import androidx.room.TransactionScope;
import androidx.work.impl.constraints.controllers.BaseConstraintController;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hl extends b02 implements Function2 {
    public final /* synthetic */ byte e;
    public boolean f;
    public /* synthetic */ Object g;
    public final /* synthetic */ Object h;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public hl(lt0 lt0Var, Object obj, Continuation continuation) {
        super(2, continuation);
        this.e = (byte) 11;
        this.h = lt0Var;
        this.g = obj;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        byte b = this.e;
        Object obj2 = this.h;
        switch (b) {
            case 0:
                hl hlVar = new hl(obj2, continuation, (byte) 0);
                hlVar.g = obj;
                return hlVar;
            case 1:
                hl hlVar2 = new hl(obj2, continuation, (byte) 1);
                hlVar2.g = obj;
                return hlVar2;
            case 2:
                hl hlVar3 = new hl(obj2, continuation, (byte) 2);
                hlVar3.g = obj;
                return hlVar3;
            case 3:
                hl hlVar4 = new hl(obj2, continuation, (byte) 3);
                hlVar4.g = obj;
                return hlVar4;
            case 4:
                return new hl((Flow) this.g, (rs1) obj2, continuation, (byte) 4);
            case 5:
                return new hl((Function2) this.g, (dc1) obj2, continuation, (byte) 5);
            case 6:
                return new hl((Function2) this.g, (oj1) obj2, continuation, (byte) 6);
            case 7:
                hl hlVar5 = new hl(obj2, continuation, (byte) 7);
                hlVar5.g = obj;
                return hlVar5;
            case 8:
                return new hl((RoomDatabase) this.g, (Function1) obj2, continuation);
            case 9:
                hl hlVar6 = new hl(obj2, continuation, (byte) 9);
                hlVar6.g = obj;
                return hlVar6;
            case 10:
                return new hl((eb0) this.g, (Activity) obj2, continuation, (byte) 10);
            case 11:
                return new hl((lt0) obj2, this.g, continuation);
            case 12:
                return new hl((Function2) this.g, (ma1) obj2, continuation, (byte) 12);
            case 13:
                hl hlVar7 = new hl(obj2, continuation, (byte) 13);
                hlVar7.g = obj;
                return hlVar7;
            case 14:
                return new hl((s52) this.g, (Function0) obj2, continuation, (byte) 14);
            default:
                hl hlVar8 = new hl(obj2, continuation, (byte) 15);
                hlVar8.g = obj;
                return hlVar8;
        }
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        switch (this.e) {
            case 0:
                return ((hl) e((FlowCollector) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 1:
                return ((hl) e((ae1) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 2:
                return ((hl) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 3:
                return ((hl) e((ae1) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 4:
                return ((hl) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 5:
                return ((hl) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 6:
                return ((hl) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 7:
                return ((hl) e((TransactionScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 8:
                return ((hl) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 9:
                return ((hl) e((LiveDataScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 10:
                return ((hl) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 11:
                return ((hl) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 12:
                return ((hl) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 13:
                return ((hl) e((TransactionScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 14:
                return ((hl) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            default:
                return ((hl) e(obj, (Continuation) obj2)).k(w82.INSTANCE);
        }
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        byte b = this.e;
        byte b2 = 0;
        Object obj2 = this.h;
        switch (b) {
            case 0:
                FlowCollector<? super Object> flowCollector = (FlowCollector) this.g;
                Object obj3 = qt.COROUTINE_SUSPENDED;
                boolean z = this.f;
                if (!z) {
                    d72.y(obj);
                    this.g = null;
                    this.f = true;
                    Object objCollect = ((jl) ((il) obj2)).flow.collect(flowCollector, this);
                    if (objCollect != obj3) {
                        objCollect = w82.INSTANCE;
                    }
                    if (objCollect == obj3) {
                        return obj3;
                    }
                } else {
                    if (!z) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
            case 1:
                BaseConstraintController baseConstraintController = (BaseConstraintController) obj2;
                qt qtVar = qt.COROUTINE_SUSPENDED;
                boolean z2 = this.f;
                if (!z2) {
                    d72.y(obj);
                    ae1 ae1Var = (ae1) this.g;
                    ie ieVar = new ie(baseConstraintController, ae1Var);
                    baseConstraintController.a.addListener(ieVar);
                    he heVar = new he(baseConstraintController, ieVar, b2);
                    this.f = true;
                    if (zd1.a(ae1Var, heVar, this) == qtVar) {
                        return qtVar;
                    }
                } else {
                    if (!z2) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
            case 2:
                tf tfVar = (tf) obj2;
                qt qtVar2 = qt.COROUTINE_SUSPENDED;
                boolean z3 = this.f;
                if (!z3) {
                    d72.y(obj);
                    lt0 lt0Var = new lt0(tfVar.a, ((CoroutineScope) this.g).getCoroutineContext());
                    Function2 function2 = tfVar.b;
                    this.f = true;
                    if (function2.invoke(lt0Var, this) == qtVar2) {
                        return qtVar2;
                    }
                } else {
                    if (!z3) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                tfVar.e.invoke();
                return w82.INSTANCE;
            case 3:
                ae1 ae1Var2 = (ae1) this.g;
                qt qtVar3 = qt.COROUTINE_SUSPENDED;
                boolean z4 = this.f;
                if (!z4) {
                    d72.y(obj);
                    this.g = null;
                    this.f = true;
                    if (((fl) obj2).b(ae1Var2, this) == qtVar3) {
                        return qtVar3;
                    }
                } else {
                    if (!z4) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
            case 4:
                qt qtVar4 = qt.COROUTINE_SUSPENDED;
                boolean z5 = this.f;
                if (!z5) {
                    d72.y(obj);
                    this.f = true;
                    if (((Flow) this.g).collect((rs1) obj2, this) == qtVar4) {
                        return qtVar4;
                    }
                } else {
                    if (!z5) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
            case 5:
                qt qtVar5 = qt.COROUTINE_SUSPENDED;
                boolean z6 = this.f;
                if (!z6) {
                    d72.y(obj);
                    this.f = true;
                    Object objInvoke = ((Function2) this.g).invoke((dc1) obj2, this);
                    return objInvoke == qtVar5 ? qtVar5 : objInvoke;
                }
                if (z6) {
                    d72.y(obj);
                    return obj;
                }
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            case 6:
                qt qtVar6 = qt.COROUTINE_SUSPENDED;
                boolean z7 = this.f;
                if (z7) {
                    if (z7) {
                        d72.y(obj);
                        return obj;
                    }
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                d72.y(obj);
                Function2 function3 = (Function2) this.g;
                Object obj4 = ((oj1) obj2).element;
                this.f = true;
                Object objInvoke2 = function3.invoke(obj4, this);
                return objInvoke2 == qtVar6 ? qtVar6 : objInvoke2;
            case 7:
                qt qtVar7 = qt.COROUTINE_SUSPENDED;
                boolean z8 = this.f;
                if (z8) {
                    if (z8) {
                        d72.y(obj);
                        return obj;
                    }
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                d72.y(obj);
                TransactionScope transactionScope = (TransactionScope) this.g;
                this.f = true;
                Object objInvoke3 = ((Function2) obj2).invoke(transactionScope, this);
                return objInvoke3 == qtVar7 ? qtVar7 : objInvoke3;
            case 8:
                qt qtVar8 = qt.COROUTINE_SUSPENDED;
                boolean z9 = this.f;
                if (z9) {
                    if (z9) {
                        d72.y(obj);
                        return obj;
                    }
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                d72.y(obj);
                RoomDatabase roomDatabase = (RoomDatabase) this.g;
                rv rvVar = new rv(roomDatabase, (Function1) obj2, null);
                this.f = true;
                Object objUseConnection = roomDatabase.useConnection(false, rvVar, this);
                return objUseConnection == qtVar8 ? qtVar8 : objUseConnection;
            case 9:
                qt qtVar9 = qt.COROUTINE_SUSPENDED;
                boolean z10 = this.f;
                if (!z10) {
                    d72.y(obj);
                    sa0 sa0Var = new sa0((LiveDataScope) this.g, (byte) 1);
                    this.f = true;
                    if (((Flow) obj2).collect(sa0Var, this) == qtVar9) {
                        return qtVar9;
                    }
                } else {
                    if (!z10) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
            case 10:
                eb0 eb0Var = (eb0) this.g;
                qt qtVar10 = qt.COROUTINE_SUSPENDED;
                boolean z11 = this.f;
                if (!z11) {
                    d72.y(obj);
                    Flow flowL = ah2.l(new pa0(eb0Var.a.a((Activity) obj2), eb0Var, (byte) 2));
                    sa0 sa0Var2 = new sa0(eb0Var, (byte) 2);
                    this.f = true;
                    if (flowL.collect(sa0Var2, this) == qtVar10) {
                        return qtVar10;
                    }
                } else {
                    if (!z11) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
            case 11:
                gt gtVar = ((lt0) obj2).a;
                qt qtVar11 = qt.COROUTINE_SUSPENDED;
                boolean z12 = this.f;
                if (!z12) {
                    d72.y(obj);
                    this.f = true;
                    if (gtVar.d(this) == qtVar11) {
                        return qtVar11;
                    }
                } else {
                    if (!z12) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                gtVar.setValue(this.g);
                return w82.INSTANCE;
            case 12:
                qt qtVar12 = qt.COROUTINE_SUSPENDED;
                boolean z13 = this.f;
                if (!z13) {
                    d72.y(obj);
                    this.f = true;
                    Object objInvoke4 = ((Function2) this.g).invoke((ma1) obj2, this);
                    return objInvoke4 == qtVar12 ? qtVar12 : objInvoke4;
                }
                if (z13) {
                    d72.y(obj);
                    return obj;
                }
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            case 13:
                qt qtVar13 = qt.COROUTINE_SUSPENDED;
                boolean z14 = this.f;
                if (z14) {
                    if (z14) {
                        d72.y(obj);
                        return obj;
                    }
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                d72.y(obj);
                TransactionScope transactionScope2 = (TransactionScope) this.g;
                this.f = true;
                Object objA = ((s52) obj2).a(transactionScope2, this);
                return objA == qtVar13 ? qtVar13 : objA;
            case 14:
                Function0 function0 = (Function0) obj2;
                qt qtVar14 = qt.COROUTINE_SUSPENDED;
                boolean z15 = this.f;
                try {
                    if (!z15) {
                        d72.y(obj);
                        s52 s52Var = (s52) this.g;
                        this.f = true;
                        obj = s52Var.b(this);
                        if (obj == qtVar14) {
                            return qtVar14;
                        }
                    } else {
                        if (!z15) {
                            my1.k("call to 'resume' before 'invoke' with coroutine");
                            return null;
                        }
                        d72.y(obj);
                    }
                    function0.invoke();
                    return w82.INSTANCE;
                } catch (Throwable th) {
                    function0.invoke();
                    throw th;
                }
            default:
                Object obj5 = this.g;
                qt qtVar15 = qt.COROUTINE_SUSPENDED;
                boolean z16 = this.f;
                if (!z16) {
                    d72.y(obj);
                    this.g = null;
                    this.f = true;
                    if (((FlowCollector) obj2).emit(obj5, this) == qtVar15) {
                        return qtVar15;
                    }
                } else {
                    if (!z16) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public hl(RoomDatabase roomDatabase, Function1 function1, Continuation continuation) {
        super(2, continuation);
        this.e = (byte) 8;
        this.g = roomDatabase;
        this.h = function1;
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ hl(Object obj, Object obj2, Continuation continuation, byte b) {
        super(2, continuation);
        this.e = b;
        this.g = obj;
        this.h = obj2;
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ hl(Object obj, Continuation continuation, byte b) {
        super(2, continuation);
        this.e = b;
        this.h = obj;
    }
}
