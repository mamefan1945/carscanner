package defpackage;

import android.app.Activity;
import com.google.android.gms.common.api.internal.LifecycleCallback;
import com.google.android.gms.common.api.internal.LifecycleFragment;
import java.lang.ref.WeakReference;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mm3 extends LifecycleCallback {
    public final ArrayList a;

    public mm3(LifecycleFragment lifecycleFragment) {
        super(lifecycleFragment);
        this.a = new ArrayList();
        this.mLifecycleFragment.addCallback("TaskOnStopCallback", this);
    }

    public static mm3 a(Activity activity) {
        mm3 mm3Var;
        LifecycleFragment fragment = LifecycleCallback.getFragment(activity);
        synchronized (fragment) {
            try {
                mm3Var = (mm3) fragment.getCallbackOrNull("TaskOnStopCallback", mm3.class);
                if (mm3Var == null) {
                    mm3Var = new mm3(fragment);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return mm3Var;
    }

    public final void b(kj3 kj3Var) {
        ArrayList arrayList = this.a;
        synchronized (arrayList) {
            arrayList.add(new WeakReference(kj3Var));
        }
    }

    @Override // com.google.android.gms.common.api.internal.LifecycleCallback
    public final void onStop() {
        ArrayList arrayList = this.a;
        synchronized (arrayList) {
            try {
                int size = arrayList.size();
                int i = 0;
                while (i < size) {
                    Object obj = arrayList.get(i);
                    i++;
                    kj3 kj3Var = (kj3) ((WeakReference) obj).get();
                    if (kj3Var != null) {
                        kj3Var.zzb();
                    }
                }
                arrayList.clear();
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}
