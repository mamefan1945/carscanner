package defpackage;

import android.content.Context;
import android.os.SystemClock;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.work.CoroutineWorker;
import androidx.work.impl.background.systemalarm.RescheduleReceiver;
import androidx.work.impl.utils.PackageManagerHelper;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dc extends b02 implements Function2 {
    public final /* synthetic */ byte e;
    public boolean f;
    public final /* synthetic */ Object g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ dc(Object obj, Continuation continuation, byte b) {
        super(2, continuation);
        this.e = b;
        this.g = obj;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        byte b = this.e;
        Object obj2 = this.g;
        switch (b) {
            case 0:
                return new dc((ec) obj2, continuation, (byte) 0);
            case 1:
                return new dc((tf) obj2, continuation, (byte) 1);
            case 2:
                return new dc((CoroutineWorker) obj2, continuation, (byte) 2);
            case 3:
                return new dc((pa0) obj2, continuation, (byte) 3);
            case 4:
                return new dc((pp) obj2, continuation, (byte) 4);
            case 5:
                return new dc((s52) obj2, continuation, (byte) 5);
            case 6:
                dc dcVar = new dc((Context) obj2, continuation, (byte) 6);
                dcVar.f = ((Boolean) obj).booleanValue();
                return dcVar;
            default:
                return new dc((ei2) obj2, continuation, (byte) 7);
        }
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        switch (this.e) {
            case 0:
                return ((dc) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 1:
                return ((dc) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 2:
                return ((dc) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 3:
                return ((dc) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 4:
                return ((dc) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 5:
                return ((dc) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 6:
                Boolean bool = (Boolean) obj;
                bool.booleanValue();
                return ((dc) e(bool, (Continuation) obj2)).k(w82.INSTANCE);
            default:
                return ((dc) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
        }
    }

    @Override // defpackage.je
    public final Object k(Object obj) throws Throwable {
        switch (this.e) {
            case 0:
                qt qtVar = qt.COROUTINE_SUSPENDED;
                boolean z = this.f;
                if (!z) {
                    d72.y(obj);
                    long j = ((ec) this.g).e;
                    this.f = true;
                    if (wx.b(j, this) == qtVar) {
                        return qtVar;
                    }
                } else {
                    if (!z) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                ec ecVar = (ec) this.g;
                synchronized (ecVar.d) {
                    try {
                        if (SystemClock.uptimeMillis() - ecVar.g.get() >= ecVar.e && ecVar.f.get() == 0) {
                            sm0 sm0Var = ecVar.c;
                            if (sm0Var == null) {
                                throw new IllegalStateException("onAutoCloseCallback is null but it should  have been set before use. Please file a bug against Room at: https://issuetracker.google.com/issues/new?component=413107&template=1096568");
                            }
                            sm0Var.invoke();
                            SupportSQLiteDatabase supportSQLiteDatabase = ecVar.h;
                            if (supportSQLiteDatabase != null && supportSQLiteDatabase.isOpen()) {
                                supportSQLiteDatabase.close();
                            }
                            ecVar.h = null;
                        }
                    } catch (Throwable th) {
                        throw th;
                    }
                }
                return w82.INSTANCE;
            case 1:
                tf tfVar = (tf) this.g;
                qt qtVar2 = qt.COROUTINE_SUSPENDED;
                boolean z2 = this.f;
                if (!z2) {
                    d72.y(obj);
                    long j2 = tfVar.c;
                    this.f = true;
                    if (wx.b(j2, this) == qtVar2) {
                        return qtVar2;
                    }
                } else {
                    if (!z2) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                if (!tfVar.a.hasActiveObservers()) {
                    rx1 rx1Var = tfVar.f;
                    if (rx1Var != null) {
                        int i = dn0.a;
                        rx1Var.c(null);
                    }
                    tfVar.f = null;
                }
                return w82.INSTANCE;
            case 2:
                qt qtVar3 = qt.COROUTINE_SUSPENDED;
                boolean z3 = this.f;
                if (z3) {
                    if (z3) {
                        d72.y(obj);
                        return obj;
                    }
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                d72.y(obj);
                CoroutineWorker coroutineWorker = (CoroutineWorker) this.g;
                this.f = true;
                Object foregroundInfo = coroutineWorker.getForegroundInfo(this);
                return foregroundInfo == qtVar3 ? qtVar3 : foregroundInfo;
            case 3:
                qt qtVar4 = qt.COROUTINE_SUSPENDED;
                boolean z4 = this.f;
                if (!z4) {
                    d72.y(obj);
                    pa0 pa0Var = (pa0) this.g;
                    this.f = true;
                    Object objCollect = pa0Var.collect(d71.INSTANCE, this);
                    if (objCollect != qtVar4) {
                        objCollect = w82.INSTANCE;
                    }
                    if (objCollect == qtVar4) {
                        return qtVar4;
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
                qt qtVar5 = qt.COROUTINE_SUSPENDED;
                boolean z5 = this.f;
                if (z5) {
                    if (z5) {
                        d72.y(obj);
                        return obj;
                    }
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                d72.y(obj);
                pp ppVar = (pp) this.g;
                this.f = true;
                Object objS = ppVar.s(this);
                return objS == qtVar5 ? qtVar5 : objS;
            case 5:
                qt qtVar6 = qt.COROUTINE_SUSPENDED;
                boolean z6 = this.f;
                if (!z6) {
                    d72.y(obj);
                    s52 s52Var = (s52) this.g;
                    this.f = true;
                    if (s52Var.g(this) == qtVar6) {
                        return qtVar6;
                    }
                } else {
                    if (!z6) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
            case 6:
                d72.y(obj);
                PackageManagerHelper.setComponentEnabled((Context) this.g, RescheduleReceiver.class, this.f);
                return w82.INSTANCE;
            default:
                qt qtVar7 = qt.COROUTINE_SUSPENDED;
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
                ei2 ei2Var = (ei2) this.g;
                this.f = true;
                Object objC = ei2Var.c(this);
                return objC == qtVar7 ? qtVar7 : objC;
        }
    }
}
