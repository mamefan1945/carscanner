package androidx.car.app;

import android.util.Log;
import androidx.lifecycle.Lifecycle;
import defpackage.bv0;
import defpackage.gr1;
import defpackage.h22;
import defpackage.my1;
import defpackage.p5;
import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Collection;
import java.util.Collections;
import java.util.Deque;
import java.util.Iterator;
import java.util.List;
import java.util.Locale;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ScreenManager implements bv0 {
    public final ArrayDeque a = new ArrayDeque();
    public final CarContext b;
    public final Lifecycle c;

    public ScreenManager(CarContext carContext, Lifecycle lifecycle) {
        this.b = carContext;
        this.c = lifecycle;
        lifecycle.addObserver(new gr1(this));
    }

    public static void d(Screen screen, boolean z) {
        Lifecycle.State currentState = screen.getLifecycle().getCurrentState();
        if (currentState.isAtLeast(Lifecycle.State.RESUMED)) {
            screen.dispatchLifecycleEvent(Lifecycle.Event.ON_PAUSE);
        }
        if (currentState.isAtLeast(Lifecycle.State.STARTED)) {
            screen.dispatchLifecycleEvent(Lifecycle.Event.ON_STOP);
        }
        if (z) {
            screen.dispatchLifecycleEvent(Lifecycle.Event.ON_DESTROY);
        }
    }

    public final void a(List list) {
        Screen top = getTop();
        top.setUseLastTemplateId(true);
        ((b) this.b.getCarService(b.class)).c.dispatch("app", "invalidate", new p5((byte) 9));
        Lifecycle lifecycle = this.c;
        if (lifecycle.getCurrentState().isAtLeast(Lifecycle.State.STARTED)) {
            top.dispatchLifecycleEvent(Lifecycle.Event.ON_START);
        }
        Iterator it = list.iterator();
        while (it.hasNext()) {
            Screen screen = (Screen) it.next();
            if (Log.isLoggable("CarApp", 3)) {
                Log.d("CarApp", "Popping screen " + screen + " off the screen stack");
            }
            d(screen, true);
        }
        if (Log.isLoggable("CarApp", 3)) {
            Log.d("CarApp", "Screen " + top + " is at the top of the screen stack");
        }
        if (lifecycle.getCurrentState().isAtLeast(Lifecycle.State.RESUMED) && this.a.contains(top)) {
            top.dispatchLifecycleEvent(Lifecycle.Event.ON_RESUME);
        }
    }

    public final void b(Screen screen, boolean z) {
        this.a.push(screen);
        Lifecycle lifecycle = this.c;
        if (z && lifecycle.getCurrentState().isAtLeast(Lifecycle.State.CREATED)) {
            screen.dispatchLifecycleEvent(Lifecycle.Event.ON_CREATE);
        }
        if (screen.getLifecycle().getCurrentState().isAtLeast(Lifecycle.State.CREATED) && lifecycle.getCurrentState().isAtLeast(Lifecycle.State.STARTED)) {
            ((b) this.b.getCarService(b.class)).c.dispatch("app", "invalidate", new p5((byte) 9));
            screen.dispatchLifecycleEvent(Lifecycle.Event.ON_START);
        }
    }

    public final void c(Screen screen) {
        if (Log.isLoggable("CarApp", 3)) {
            Log.d("CarApp", "Pushing screen " + screen + " to the top of the screen stack");
        }
        ArrayDeque arrayDeque = this.a;
        boolean zContains = arrayDeque.contains(screen);
        Lifecycle lifecycle = this.c;
        if (!zContains) {
            Screen screen2 = (Screen) arrayDeque.peek();
            b(screen, true);
            if (arrayDeque.contains(screen)) {
                if (screen2 != null) {
                    d(screen2, false);
                }
                if (lifecycle.getCurrentState().isAtLeast(Lifecycle.State.RESUMED)) {
                    screen.dispatchLifecycleEvent(Lifecycle.Event.ON_RESUME);
                    return;
                }
                return;
            }
            return;
        }
        Screen screen3 = (Screen) arrayDeque.peek();
        if (screen3 == null || screen3 == screen) {
            return;
        }
        arrayDeque.remove(screen);
        b(screen, false);
        d(screen3, false);
        if (lifecycle.getCurrentState().isAtLeast(Lifecycle.State.RESUMED)) {
            screen.dispatchLifecycleEvent(Lifecycle.Event.ON_RESUME);
        }
    }

    public Collection<Screen> getScreenStack() {
        return new ArrayList(this.a);
    }

    public Deque<Screen> getScreenStackInternal() {
        return this.a;
    }

    public int getStackSize() {
        return this.a.size();
    }

    public Screen getTop() {
        h22.a();
        Screen screen = (Screen) this.a.peek();
        Objects.requireNonNull(screen);
        return screen;
    }

    public void pop() {
        h22.a();
        if (this.c.getCurrentState().equals(Lifecycle.State.DESTROYED)) {
            if (Log.isLoggable("CarApp", 3)) {
                Log.d("CarApp", "Popping screens after the DESTROYED state is a no-op");
            }
        } else {
            ArrayDeque arrayDeque = this.a;
            if (arrayDeque.size() > 1) {
                a(Collections.singletonList((Screen) arrayDeque.pop()));
            }
        }
    }

    public void popTo(String str) {
        h22.a();
        Objects.requireNonNull(str);
        if (this.c.getCurrentState().equals(Lifecycle.State.DESTROYED)) {
            if (Log.isLoggable("CarApp", 3)) {
                Log.d("CarApp", "Popping screens after the DESTROYED state is a no-op");
                return;
            }
            return;
        }
        ArrayList arrayList = new ArrayList();
        while (true) {
            ArrayDeque arrayDeque = this.a;
            if (arrayDeque.size() <= 1 || str.equals(getTop().getMarker())) {
                break;
            } else {
                arrayList.add((Screen) arrayDeque.pop());
            }
        }
        if (arrayList.isEmpty()) {
            return;
        }
        a(arrayList);
    }

    public void popToRoot() {
        h22.a();
        if (this.c.getCurrentState().equals(Lifecycle.State.DESTROYED)) {
            if (Log.isLoggable("CarApp", 3)) {
                Log.d("CarApp", "Popping screens after the DESTROYED state is a no-op");
                return;
            }
            return;
        }
        ArrayDeque arrayDeque = this.a;
        if (arrayDeque.size() <= 1) {
            return;
        }
        ArrayList arrayList = new ArrayList();
        while (arrayDeque.size() > 1) {
            arrayList.add((Screen) arrayDeque.pop());
        }
        a(arrayList);
    }

    public void push(Screen screen) {
        h22.a();
        Lifecycle.State currentState = this.c.getCurrentState();
        Lifecycle.State state = Lifecycle.State.DESTROYED;
        if (currentState.equals(state)) {
            if (Log.isLoggable("CarApp", 3)) {
                Log.d("CarApp", "Pushing screens after the DESTROYED state is a no-op");
            }
        } else if (screen.getLifecycle().getCurrentState().equals(state)) {
            my1.k(String.format(Locale.US, "Failed to push screen (%s), because it has already been destroyed. Please note that screens are single-use, so a fresh instance is required every time you call screenManager.push().", screen));
        } else {
            c(screen);
        }
    }

    public void pushForResult(Screen screen, OnScreenResultListener onScreenResultListener) {
        h22.a();
        if (this.c.getCurrentState().equals(Lifecycle.State.DESTROYED)) {
            if (Log.isLoggable("CarApp", 3)) {
                Log.d("CarApp", "Pushing screens after the DESTROYED state is a no-op");
            }
        } else {
            Objects.requireNonNull(screen);
            Objects.requireNonNull(onScreenResultListener);
            screen.setOnScreenResultListener(onScreenResultListener);
            c(screen);
        }
    }

    public void remove(Screen screen) {
        h22.a();
        Objects.requireNonNull(screen);
        if (this.c.getCurrentState().equals(Lifecycle.State.DESTROYED)) {
            if (Log.isLoggable("CarApp", 3)) {
                Log.d("CarApp", "Popping screens after the DESTROYED state is a no-op");
                return;
            }
            return;
        }
        ArrayDeque arrayDeque = this.a;
        if (arrayDeque.size() <= 1) {
            return;
        }
        if (screen.equals(getTop())) {
            arrayDeque.pop();
            a(Collections.singletonList(screen));
        } else if (arrayDeque.remove(screen)) {
            screen.dispatchLifecycleEvent(Lifecycle.Event.ON_DESTROY);
        }
    }
}
