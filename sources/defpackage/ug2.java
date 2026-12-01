package defpackage;

import android.content.Context;
import androidx.concurrent.futures.ListenableFutureKt;
import androidx.work.ForegroundInfo;
import androidx.work.ForegroundUpdater;
import androidx.work.ListenableWorker;
import androidx.work.Logger;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.utils.WorkForegroundKt;
import com.google.common.util.concurrent.ListenableFuture;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ug2 extends b02 implements Function2 {
    public byte e;
    public final /* synthetic */ ListenableWorker f;
    public final /* synthetic */ WorkSpec g;
    public final /* synthetic */ ForegroundUpdater h;
    public final /* synthetic */ Context i;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ug2(ListenableWorker listenableWorker, WorkSpec workSpec, ForegroundUpdater foregroundUpdater, Context context, Continuation continuation) {
        super(2, continuation);
        this.f = listenableWorker;
        this.g = workSpec;
        this.h = foregroundUpdater;
        this.i = context;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        return new ug2(this.f, this.g, this.h, this.i, continuation);
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((ug2) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) throws Throwable {
        qt qtVar = qt.COROUTINE_SUSPENDED;
        byte b = this.e;
        ListenableWorker listenableWorker = this.f;
        if (b == 0) {
            d72.y(obj);
            ListenableFuture<ForegroundInfo> foregroundInfoAsync = listenableWorker.getForegroundInfoAsync();
            foregroundInfoAsync.getClass();
            this.e = (byte) 1;
            obj = gi2.a(foregroundInfoAsync, listenableWorker, this);
            if (obj != qtVar) {
            }
        }
        if (b != 1) {
            if (b == 2) {
                d72.y(obj);
                return obj;
            }
            my1.k("call to 'resume' before 'invoke' with coroutine");
            return null;
        }
        d72.y(obj);
        ForegroundInfo foregroundInfo = (ForegroundInfo) obj;
        WorkSpec workSpec = this.g;
        if (foregroundInfo == null) {
            my1.k(b2.s(new StringBuilder("Worker was marked important ("), workSpec.workerClassName, ") but did not provide ForegroundInfo"));
            return null;
        }
        String str = WorkForegroundKt.a;
        Logger.get().debug(str, "Updating notification for " + workSpec.workerClassName);
        ListenableFuture foregroundAsync = this.h.setForegroundAsync(this.i, listenableWorker.getId(), foregroundInfo);
        foregroundAsync.getClass();
        this.e = (byte) 2;
        Object objAwait = ListenableFutureKt.await(foregroundAsync, this);
        return objAwait == qtVar ? qtVar : objAwait;
    }
}
