package defpackage;

import androidx.activity.result.ActivityResultCallback;
import androidx.activity.result.ActivityResultRegistry;
import androidx.activity.result.contract.ActivityResultContract;
import androidx.arch.core.util.Function;
import androidx.fragment.app.Fragment;
import java.util.concurrent.atomic.AtomicReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jc0 extends lc0 {
    public final /* synthetic */ Function a;
    public final /* synthetic */ AtomicReference b;
    public final /* synthetic */ ActivityResultContract c;
    public final /* synthetic */ ActivityResultCallback d;
    public final /* synthetic */ Fragment e;

    public jc0(Fragment fragment, Function function, AtomicReference atomicReference, ActivityResultContract activityResultContract, ActivityResultCallback activityResultCallback) {
        this.e = fragment;
        this.a = function;
        this.b = atomicReference;
        this.c = activityResultContract;
        this.d = activityResultCallback;
    }

    @Override // defpackage.lc0
    public final void a() {
        Fragment fragment = this.e;
        this.b.set(((ActivityResultRegistry) this.a.apply(null)).register(fragment.generateActivityResultKey(), fragment, this.c, this.d));
    }
}
