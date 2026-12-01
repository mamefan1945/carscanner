package defpackage;

import android.app.Activity;
import androidx.window.area.WindowAreaPresentationSessionCallback;
import androidx.window.area.WindowAreaSessionCallback;
import androidx.window.area.a;
import java.util.concurrent.Executor;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class se2 extends b02 implements Function2 {
    public final /* synthetic */ byte e;
    public boolean f;
    public final /* synthetic */ a g;
    public final /* synthetic */ Activity h;
    public final /* synthetic */ Executor i;
    public final /* synthetic */ Object j;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ se2(a aVar, Activity activity, Executor executor, Object obj, Continuation continuation, byte b) {
        super(2, continuation);
        this.e = b;
        this.g = aVar;
        this.h = activity;
        this.i = executor;
        this.j = obj;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        byte b = this.e;
        Object obj2 = this.j;
        switch (b) {
            case 0:
                return new se2(this.g, this.h, this.i, (WindowAreaPresentationSessionCallback) obj2, continuation, (byte) 0);
            default:
                return new se2(this.g, this.h, this.i, (WindowAreaSessionCallback) obj2, continuation, (byte) 1);
        }
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        CoroutineScope coroutineScope = (CoroutineScope) obj;
        Continuation continuation = (Continuation) obj2;
        switch (this.e) {
            case 0:
                break;
        }
        return ((se2) e(coroutineScope, continuation)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        byte b = this.e;
        Object obj2 = this.j;
        Executor executor = this.i;
        Activity activity = this.h;
        a aVar = this.g;
        switch (b) {
            case 0:
                qt qtVar = qt.COROUTINE_SUSPENDED;
                boolean z = this.f;
                if (!z) {
                    d72.y(obj);
                    Flow windowAreaInfos = aVar.getWindowAreaInfos();
                    this.f = true;
                    if (pl0.k(windowAreaInfos, this) == qtVar) {
                        return qtVar;
                    }
                } else {
                    if (!z) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                ne2 ne2Var = a.Companion;
                aVar.b(activity, executor, (WindowAreaPresentationSessionCallback) obj2);
                return w82.INSTANCE;
            default:
                qt qtVar2 = qt.COROUTINE_SUSPENDED;
                boolean z2 = this.f;
                if (!z2) {
                    d72.y(obj);
                    Flow windowAreaInfos2 = aVar.getWindowAreaInfos();
                    this.f = true;
                    if (pl0.k(windowAreaInfos2, this) == qtVar2) {
                        return qtVar2;
                    }
                } else {
                    if (!z2) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                ne2 ne2Var2 = a.Companion;
                aVar.a(activity, executor, (WindowAreaSessionCallback) obj2);
                return w82.INSTANCE;
        }
    }
}
