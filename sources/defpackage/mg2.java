package defpackage;

import android.text.TextUtils;
import androidx.lifecycle.LiveData;
import androidx.work.ArrayCreatingInputMerger;
import androidx.work.ExistingWorkPolicy;
import androidx.work.ListenableWorker;
import androidx.work.Logger;
import androidx.work.OneTimeWorkRequest;
import androidx.work.Operation;
import androidx.work.OperationKt;
import androidx.work.WorkContinuation;
import androidx.work.WorkRequest;
import androidx.work.b;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.utils.LiveDataUtils;
import androidx.work.impl.utils.StatusRunnable;
import androidx.work.impl.utils.taskexecutor.TaskExecutor;
import androidx.work.impl.workers.CombineContinuationsWorker;
import com.google.common.util.concurrent.ListenableFuture;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mg2 extends WorkContinuation {
    public static final String j = Logger.tagWithPrefix("WorkContinuationImpl");
    public final yg2 a;
    public final String b;
    public final ExistingWorkPolicy c;
    public final List d;
    public final ArrayList e;
    public final ArrayList f;
    public final List g;
    public boolean h;
    public b i;

    public mg2(yg2 yg2Var, String str, ExistingWorkPolicy existingWorkPolicy, List list, List list2) {
        this.a = yg2Var;
        this.b = str;
        this.c = existingWorkPolicy;
        this.d = list;
        this.g = list2;
        this.e = new ArrayList(list.size());
        this.f = new ArrayList();
        if (list2 != null) {
            Iterator it = list2.iterator();
            while (it.hasNext()) {
                this.f.addAll(((mg2) it.next()).f);
            }
        }
        for (int i = 0; i < list.size(); i++) {
            if (existingWorkPolicy == ExistingWorkPolicy.REPLACE && ((WorkRequest) list.get(i)).getWorkSpec().getNextScheduleTimeOverride() != hu0.MAX_VALUE) {
                jj1.h("Next Schedule Time Override must be used with ExistingPeriodicWorkPolicyUPDATE (preferably) or KEEP");
                throw null;
            }
            String stringId = ((WorkRequest) list.get(i)).getStringId();
            this.e.add(stringId);
            this.f.add(stringId);
        }
    }

    public static boolean a(mg2 mg2Var, HashSet hashSet) {
        hashSet.addAll(mg2Var.e);
        HashSet hashSetB = b(mg2Var);
        Iterator it = hashSet.iterator();
        while (it.hasNext()) {
            if (hashSetB.contains((String) it.next())) {
                return true;
            }
        }
        List list = mg2Var.g;
        if (list != null && !list.isEmpty()) {
            Iterator it2 = list.iterator();
            while (it2.hasNext()) {
                if (a((mg2) it2.next(), hashSet)) {
                    return true;
                }
            }
        }
        hashSet.removeAll(mg2Var.e);
        return false;
    }

    public static HashSet b(mg2 mg2Var) {
        HashSet hashSet = new HashSet();
        List list = mg2Var.g;
        if (list != null && !list.isEmpty()) {
            Iterator it = list.iterator();
            while (it.hasNext()) {
                hashSet.addAll(((mg2) it.next()).e);
            }
        }
        return hashSet;
    }

    @Override // androidx.work.WorkContinuation
    public final WorkContinuation combineInternal(List list) {
        OneTimeWorkRequest oneTimeWorkRequestBuild = new OneTimeWorkRequest.Builder((Class<? extends ListenableWorker>) CombineContinuationsWorker.class).setInputMerger(ArrayCreatingInputMerger.class).build();
        ArrayList arrayList = new ArrayList(list.size());
        Iterator it = list.iterator();
        while (it.hasNext()) {
            arrayList.add((mg2) ((WorkContinuation) it.next()));
        }
        return new mg2(this.a, null, ExistingWorkPolicy.KEEP, Collections.singletonList(oneTimeWorkRequestBuild), arrayList);
    }

    @Override // androidx.work.WorkContinuation
    public final Operation enqueue() {
        if (this.h) {
            Logger.get().warning(j, "Already enqueued work ids (" + TextUtils.join(", ", this.e) + ")");
        } else {
            yg2 yg2Var = this.a;
            this.i = OperationKt.a(yg2Var.b.getTracer(), "EnqueueRunnable_" + this.c.name(), yg2Var.d.getSerialTaskExecutor(), new ob(this, (byte) 21));
        }
        return this.i;
    }

    @Override // androidx.work.WorkContinuation
    public final ListenableFuture getWorkInfos() {
        yg2 yg2Var = this.a;
        WorkDatabase workDatabase = yg2Var.c;
        TaskExecutor taskExecutor = yg2Var.d;
        workDatabase.getClass();
        taskExecutor.getClass();
        ArrayList arrayList = this.f;
        arrayList.getClass();
        return StatusRunnable.a(workDatabase, taskExecutor, new i(arrayList, (byte) 16));
    }

    @Override // androidx.work.WorkContinuation
    public final LiveData getWorkInfosLiveData() {
        yg2 yg2Var = this.a;
        return LiveDataUtils.dedupedMappedLiveDataFor(yg2Var.c.h().getWorkStatusPojoLiveDataForIds(this.f), WorkSpec.WORK_INFO_MAPPER, yg2Var.d);
    }

    @Override // androidx.work.WorkContinuation
    public final WorkContinuation then(List list) {
        if (list.isEmpty()) {
            return this;
        }
        return new mg2(this.a, this.b, ExistingWorkPolicy.KEEP, list, Collections.singletonList(this));
    }

    public mg2(yg2 yg2Var, List list) {
        this(yg2Var, null, ExistingWorkPolicy.KEEP, list, null);
    }
}
