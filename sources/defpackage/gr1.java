package defpackage;

import android.util.Log;
import androidx.car.app.Screen;
import androidx.car.app.ScreenManager;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import java.util.ArrayDeque;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gr1 implements bx {
    public final /* synthetic */ ScreenManager a;

    public gr1(ScreenManager screenManager) {
        this.a = screenManager;
    }

    @Override // defpackage.bx
    public final void a(LifecycleOwner lifecycleOwner) {
        Screen screenPeek = this.a.getScreenStackInternal().peek();
        if (screenPeek == null) {
            Log.e("CarApp", "Screen stack was empty during lifecycle onResume");
        } else {
            screenPeek.dispatchLifecycleEvent(Lifecycle.Event.ON_RESUME);
        }
    }

    @Override // defpackage.bx
    public final void l(LifecycleOwner lifecycleOwner) {
        Screen screenPeek = this.a.getScreenStackInternal().peek();
        if (screenPeek == null) {
            Log.e("CarApp", "Screen stack was empty during lifecycle onPause");
        } else {
            screenPeek.dispatchLifecycleEvent(Lifecycle.Event.ON_PAUSE);
        }
    }

    @Override // defpackage.bx
    public final void onDestroy(LifecycleOwner lifecycleOwner) {
        ArrayDeque arrayDeque = this.a.a;
        Iterator it = new ArrayDeque(arrayDeque).iterator();
        while (it.hasNext()) {
            ScreenManager.d((Screen) it.next(), true);
        }
        arrayDeque.clear();
        lifecycleOwner.getLifecycle().removeObserver(this);
    }

    @Override // defpackage.bx
    public final void onStart(LifecycleOwner lifecycleOwner) {
        Screen screenPeek = this.a.getScreenStackInternal().peek();
        if (screenPeek == null) {
            Log.e("CarApp", "Screen stack was empty during lifecycle onStart");
        } else {
            screenPeek.dispatchLifecycleEvent(Lifecycle.Event.ON_START);
        }
    }

    @Override // defpackage.bx
    public final void onStop(LifecycleOwner lifecycleOwner) {
        Screen screenPeek = this.a.getScreenStackInternal().peek();
        if (screenPeek == null) {
            Log.e("CarApp", "Screen stack was empty during lifecycle onStop");
        } else {
            screenPeek.dispatchLifecycleEvent(Lifecycle.Event.ON_STOP);
        }
    }

    @Override // defpackage.bx
    public final void c(LifecycleOwner lifecycleOwner) {
    }
}
