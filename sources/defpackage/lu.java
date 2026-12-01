package defpackage;

import android.os.Bundle;
import android.util.Log;
import android.view.View;
import android.view.ViewGroup;
import androidx.browser.auth.AuthTabCallback;
import androidx.car.app.IOnDoneCallback;
import androidx.emoji2.text.DefaultEmojiCompatConfig;
import androidx.emoji2.text.EmojiCompat;
import androidx.emoji2.text.FontRequestEmojiCompatConfig;
import androidx.emoji2.text.f;
import androidx.fragment.app.c;
import androidx.fragment.app.f0;
import androidx.fragment.app.g;
import androidx.lifecycle.Lifecycle;
import androidx.work.ListenableFutureKt;
import androidx.work.Logger;
import androidx.work.WorkerParameters;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.model.WorkGenerationalId;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecKt;
import androidx.work.impl.model.WorkTagDao;
import com.google.common.util.concurrent.ListenableFuture;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.Set;
import java.util.concurrent.Callable;
import java.util.concurrent.ExecutionException;
import java.util.concurrent.ThreadPoolExecutor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class lu implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ Object c;
    public final /* synthetic */ Object d;

    public /* synthetic */ lu(Lifecycle lifecycle, rk1 rk1Var, String str) {
        this.a = (byte) 5;
        this.b = lifecycle;
        this.d = rk1Var;
        this.c = str;
    }

    /* JADX WARN: Multi-variable type inference failed */
    private final void a() {
        boolean zBooleanValue;
        xd1 xd1Var = (xd1) this.b;
        ListenableFuture listenableFuture = (ListenableFuture) this.c;
        ei2 ei2Var = (ei2) this.d;
        xd1Var.getClass();
        try {
            zBooleanValue = ((Boolean) listenableFuture.get()).booleanValue();
        } catch (InterruptedException | ExecutionException unused) {
            zBooleanValue = true;
        }
        synchronized (xd1Var.k) {
            try {
                WorkGenerationalId workGenerationalIdGenerationalId = WorkSpecKt.generationalId(ei2Var.a);
                String workSpecId = workGenerationalIdGenerationalId.getWorkSpecId();
                if (xd1Var.e(workSpecId) == ei2Var) {
                    xd1Var.c(workSpecId);
                }
                Logger.get().debug(xd1.l, xd1.class.getSimpleName() + " " + workSpecId + " executed; reschedule = " + zBooleanValue);
                ArrayList arrayList = xd1Var.j;
                int size = arrayList.size();
                int i = 0;
                while (i < size) {
                    Object obj = arrayList.get(i);
                    i++;
                    ((b70) obj).onExecuted(workGenerationalIdGenerationalId, zBooleanValue);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // java.lang.Runnable
    public final void run() {
        switch (this.a) {
            case 0:
                ((AuthTabCallback) this.b).onExtraCallback((String) this.c, (Bundle) this.d);
                return;
            case 1:
                ViewGroup viewGroup = (ViewGroup) this.b;
                View view = (View) this.c;
                c cVar = (c) this.d;
                viewGroup.getClass();
                viewGroup.endViewTransition(view);
                cVar.c.a.c(cVar);
                return;
            case 2:
                f0 f0Var = (f0) this.b;
                f0 f0Var2 = (f0) this.c;
                g gVar = (g) this.d;
                wd0.a(f0Var.c, f0Var2.c, gVar.o, gVar.n, false);
                return;
            case 3:
                androidx.emoji2.text.g gVar2 = (androidx.emoji2.text.g) this.b;
                EmojiCompat.MetadataRepoLoaderCallback metadataRepoLoaderCallback = (EmojiCompat.MetadataRepoLoaderCallback) this.c;
                ThreadPoolExecutor threadPoolExecutor = (ThreadPoolExecutor) this.d;
                try {
                    FontRequestEmojiCompatConfig fontRequestEmojiCompatConfigCreate = DefaultEmojiCompatConfig.create(gVar2.a);
                    if (fontRequestEmojiCompatConfigCreate == null) {
                        throw new RuntimeException("EmojiCompat font provider not available on this device.");
                    }
                    fontRequestEmojiCompatConfigCreate.setLoadingExecutor(threadPoolExecutor);
                    fontRequestEmojiCompatConfigCreate.getMetadataRepoLoader().a(new f(metadataRepoLoaderCallback, threadPoolExecutor));
                    return;
                } catch (Throwable th) {
                    metadataRepoLoaderCallback.onFailed(th);
                    threadPoolExecutor.shutdown();
                    return;
                }
            case 4:
                a();
                return;
            case 5:
                Lifecycle lifecycle = (Lifecycle) this.b;
                rk1 rk1Var = (rk1) this.d;
                String str = (String) this.c;
                if (lifecycle != null) {
                    try {
                        if (lifecycle.getCurrentState().isAtLeast(Lifecycle.State.CREATED)) {
                            rk1Var.a();
                        } else {
                            Log.w("CarApp.Dispatch", "Lifecycle is not at least created when dispatching " + rk1Var);
                        }
                    } catch (uh e) {
                        Log.e("CarApp.Dispatch", "Serialization failure in ".concat(str), e);
                        return;
                    }
                } else {
                    Log.w("CarApp.Dispatch", "Lifecycle is not at least created when dispatching " + rk1Var);
                }
                return;
            case 6:
                IOnDoneCallback iOnDoneCallback = (IOnDoneCallback) this.b;
                String str2 = (String) this.c;
                try {
                    androidx.car.app.utils.f.g(iOnDoneCallback, str2, ((rk1) this.d).a());
                    return;
                } catch (RuntimeException e2) {
                    androidx.car.app.utils.f.f(iOnDoneCallback, str2, e2);
                    my1.m(e2);
                    return;
                } catch (uh e3) {
                    androidx.car.app.utils.f.f(iOnDoneCallback, str2, e3);
                    return;
                }
            default:
                wg2 wg2Var = (wg2) this.b;
                sx1 sx1Var = (sx1) this.c;
                WorkerParameters.RuntimeExtras runtimeExtras = (WorkerParameters.RuntimeExtras) this.d;
                final xd1 xd1Var = wg2Var.a;
                xd1Var.getClass();
                WorkGenerationalId workGenerationalId = sx1Var.a;
                final String workSpecId = workGenerationalId.getWorkSpecId();
                final ArrayList arrayList = new ArrayList();
                WorkSpec workSpec = (WorkSpec) xd1Var.e.runInTransaction(new Callable() { // from class: wd1
                    @Override // java.util.concurrent.Callable
                    public final Object call() {
                        WorkDatabase workDatabase = xd1Var.e;
                        WorkTagDao workTagDaoI = workDatabase.i();
                        String str3 = workSpecId;
                        arrayList.addAll(workTagDaoI.getTagsForWorkSpecId(str3));
                        return workDatabase.h().getWorkSpec(str3);
                    }
                });
                byte b = 16;
                if (workSpec == null) {
                    Logger.get().warning(xd1.l, "Didn't find WorkSpec for id " + workGenerationalId);
                    xd1Var.d.getMainThreadExecutor().execute(new e8(xd1Var, workGenerationalId, b));
                    return;
                }
                synchronized (xd1Var.k) {
                    try {
                        if (xd1Var.g(workSpecId)) {
                            Set set = (Set) xd1Var.h.get(workSpecId);
                            if (((sx1) set.iterator().next()).a.getGeneration() == workGenerationalId.getGeneration()) {
                                set.add(sx1Var);
                                Logger.get().debug(xd1.l, "Work " + workGenerationalId + " is already enqueued for processing");
                            } else {
                                xd1Var.d.getMainThreadExecutor().execute(new e8(xd1Var, workGenerationalId, b));
                            }
                            return;
                        }
                        if (workSpec.getGeneration() != workGenerationalId.getGeneration()) {
                            xd1Var.d.getMainThreadExecutor().execute(new e8(xd1Var, workGenerationalId, b));
                            return;
                        }
                        vh2 vh2Var = new vh2(xd1Var.b, xd1Var.c, xd1Var.d, xd1Var, xd1Var.e, workSpec, arrayList);
                        if (runtimeExtras != null) {
                            vh2Var.h = runtimeExtras;
                        }
                        ei2 ei2Var = new ei2(vh2Var);
                        at taskCoroutineDispatcher = ei2Var.e.getTaskCoroutineDispatcher();
                        hn0 hn0VarA = in0.a();
                        taskCoroutineDispatcher.getClass();
                        ListenableFuture listenableFutureB = ListenableFutureKt.b(kotlin.coroutines.f.d(taskCoroutineDispatcher, hn0VarA), new bi2(ei2Var, null));
                        listenableFutureB.addListener(new lu(xd1Var, listenableFutureB, ei2Var, (byte) 4), xd1Var.d.getMainThreadExecutor());
                        xd1Var.g.put(workSpecId, ei2Var);
                        HashSet hashSet = new HashSet();
                        hashSet.add(sx1Var);
                        xd1Var.h.put(workSpecId, hashSet);
                        Logger.get().debug(xd1.l, xd1.class.getSimpleName() + ": processing " + workGenerationalId);
                        return;
                    } catch (Throwable th2) {
                        throw th2;
                    }
                }
        }
    }

    public /* synthetic */ lu(Object obj, Object obj2, Object obj3, byte b) {
        this.a = b;
        this.b = obj;
        this.c = obj2;
        this.d = obj3;
    }
}
