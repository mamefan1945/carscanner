package defpackage;

import android.app.job.JobParameters;
import android.content.Context;
import android.graphics.Rect;
import android.graphics.Typeface;
import android.os.Bundle;
import android.util.Log;
import android.view.View;
import android.view.ViewGroup;
import androidx.activity.ComponentActivity;
import androidx.activity.OnBackPressedDispatcher;
import androidx.browser.auth.AuthTabCallback;
import androidx.car.app.CarAppService;
import androidx.car.app.Screen;
import androidx.car.app.SessionInfo;
import androidx.constraintlayout.motion.widget.ViewTransition;
import androidx.emoji2.text.d;
import androidx.fragment.app.f0;
import androidx.fragment.app.g;
import androidx.fragment.app.g0;
import androidx.fragment.app.h;
import androidx.fragment.app.strictmode.FragmentStrictMode;
import androidx.fragment.app.strictmode.Violation;
import androidx.lifecycle.Lifecycle;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.constraints.ConstraintListener;
import androidx.work.impl.constraints.trackers.ConstraintTracker;
import androidx.work.impl.model.WorkGenerationalId;
import androidx.work.impl.utils.CancelWorkRunnable;
import androidx.work.impl.utils.PreferenceUtils;
import com.bumptech.glide.RequestBuilder;
import com.google.android.datatransport.runtime.scheduling.jobscheduling.JobInfoSchedulerService;
import com.google.android.material.datepicker.f;
import com.google.android.material.textfield.TextInputLayout;
import java.text.DateFormat;
import java.util.ArrayList;
import java.util.Date;
import java.util.Iterator;
import java.util.List;
import java.util.UUID;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class e8 implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ Object c;

    public /* synthetic */ e8(de0 de0Var, View view, Rect rect) {
        this.a = (byte) 9;
        this.b = view;
        this.c = rect;
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r0v24, types: [java.util.ArrayList] */
    /* JADX WARN: Type inference failed for: r1v0, types: [byte] */
    /* JADX WARN: Type inference failed for: r1v10, types: [int] */
    /* JADX WARN: Type inference failed for: r1v11, types: [int] */
    @Override // java.lang.Runnable
    public final void run() {
        ?? r1 = 0;
        switch (this.a) {
            case 0:
                f8 f8Var = (f8) this.b;
                try {
                    ((Runnable) this.c).run();
                    return;
                } finally {
                    f8Var.b();
                }
            case 1:
                yg2 yg2Var = (yg2) this.b;
                String string = ((UUID) this.c).toString();
                string.getClass();
                CancelWorkRunnable.a(yg2Var, string);
                return;
            case 2:
                WorkDatabase workDatabase = (WorkDatabase) this.b;
                yg2 yg2Var2 = (yg2) this.c;
                Iterator it = workDatabase.h().getAllUnfinishedWork().iterator();
                while (it.hasNext()) {
                    CancelWorkRunnable.a(yg2Var2, (String) it.next());
                }
                new PreferenceUtils(workDatabase).setLastCancelAllTimeMillis(yg2Var2.b.getClock().currentTimeMillis());
                return;
            case 3:
                CarAppService carAppService = (CarAppService) this.b;
                SessionInfo sessionInfo = (SessionInfo) this.c;
                String str = CarAppService.SERVICE_INTERFACE;
                carAppService.b(sessionInfo);
                return;
            case 4:
                ComponentActivity componentActivity = (ComponentActivity) this.b;
                OnBackPressedDispatcher onBackPressedDispatcher = (OnBackPressedDispatcher) this.c;
                int i = ComponentActivity.a;
                componentActivity.getLifecycle().addObserver(new zp(onBackPressedDispatcher, componentActivity, r1));
                return;
            case 5:
                List list = (List) this.b;
                ConstraintTracker constraintTracker = (ConstraintTracker) this.c;
                Iterator it2 = list.iterator();
                while (it2.hasNext()) {
                    ((ConstraintListener) it2.next()).a(constraintTracker.e);
                }
                return;
            case 6:
                ((AuthTabCallback) this.b).onWarmupCompleted((Bundle) this.c);
                return;
            case 7:
                f fVar = (f) this.b;
                String str2 = (String) this.c;
                TextInputLayout textInputLayout = fVar.a;
                DateFormat dateFormat = fVar.c;
                Context context = textInputLayout.getContext();
                textInputLayout.setError(context.getString(qh1.mtrl_picker_invalid_format) + "\n" + String.format(context.getString(qh1.mtrl_picker_invalid_format_use), str2.replace(' ', (char) 160)) + "\n" + String.format(context.getString(qh1.mtrl_picker_invalid_format_example), dateFormat.format(new Date(u92.h().getTimeInMillis())).replace(' ', (char) 160)));
                fVar.a();
                return;
            case 8:
                ((h) this.b).a((f0) this.c);
                return;
            case 9:
                de0.e((View) this.b, (Rect) this.c);
                return;
            case 10:
                g gVar = (g) this.b;
                ViewGroup viewGroup = (ViewGroup) this.c;
                viewGroup.getClass();
                ?? r0 = gVar.c;
                int size = r0.size();
                while (r1 < size) {
                    Object obj = r0.get(r1);
                    r1++;
                    f0 f0Var = ((px) obj).a;
                    View view = f0Var.c.getView();
                    if (view != null) {
                        f0Var.a.b(view, viewGroup);
                    }
                }
                return;
            case 11:
                ((d) this.b).a.onFailed((Throwable) this.c);
                return;
            case 12:
                String str3 = (String) this.b;
                Violation violation = (Violation) this.c;
                FragmentStrictMode fragmentStrictMode = FragmentStrictMode.INSTANCE;
                Log.e("FragmentStrictMode", "Policy violation with PENALTY_DEATH in ".concat(str3), violation);
                throw violation;
            case 13:
                ((ej) this.b).f((nh0) this.c, w82.INSTANCE);
                return;
            case 14:
                JobInfoSchedulerService jobInfoSchedulerService = (JobInfoSchedulerService) this.b;
                JobParameters jobParameters = (JobParameters) this.c;
                int i2 = JobInfoSchedulerService.a;
                jobInfoSchedulerService.jobFinished(jobParameters, false);
                return;
            case 15:
                ((yx0) this.b).a((RequestBuilder) this.c);
                return;
            case 16:
                xd1 xd1Var = (xd1) this.b;
                WorkGenerationalId workGenerationalId = (WorkGenerationalId) this.c;
                synchronized (xd1Var.k) {
                    try {
                        ArrayList arrayList = xd1Var.j;
                        int size2 = arrayList.size();
                        int i3 = 0;
                        while (i3 < size2) {
                            Object obj2 = arrayList.get(i3);
                            i3++;
                            ((b70) obj2).onExecuted(workGenerationalId, false);
                        }
                    } catch (Throwable th) {
                        throw th;
                    }
                    break;
                }
                return;
            case 17:
                ((ml1) this.b).c((Typeface) this.c);
                return;
            case 18:
                ((Screen) this.b).a((Lifecycle.Event) this.c);
                return;
            case 19:
                g0 g0Var = (g0) this.b;
                f0 f0Var2 = (f0) this.c;
                g0Var.b.remove(f0Var2);
                g0Var.c.remove(f0Var2);
                return;
            case 20:
                ((wg2) ((vn) this.b).b).b((sx1) this.c, 3);
                return;
            case 21:
                Runnable runnable = (Runnable) this.c;
                f8 f8Var2 = (f8) this.b;
                try {
                    runnable.run();
                    return;
                } finally {
                    f8Var2.b();
                }
            default:
                ViewTransition viewTransition = (ViewTransition) this.b;
                View[] viewArr = (View[]) this.c;
                if (viewTransition.p != -1) {
                    for (View view2 : viewArr) {
                        view2.setTag(viewTransition.p, Long.valueOf(System.nanoTime()));
                    }
                }
                if (viewTransition.q != -1) {
                    for (View view3 : viewArr) {
                        view3.setTag(viewTransition.q, null);
                    }
                    return;
                }
                return;
        }
    }

    public /* synthetic */ e8(Object obj, Object obj2, byte b) {
        this.a = b;
        this.b = obj;
        this.c = obj2;
    }

    public /* synthetic */ e8(Runnable runnable, f8 f8Var) {
        this.a = (byte) 21;
        this.c = runnable;
        this.b = f8Var;
    }
}
