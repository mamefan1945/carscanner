package defpackage;

import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.Observer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class kt0 {
    public final Observer a;
    public boolean b;
    public int c = -1;
    public final /* synthetic */ LiveData d;

    public kt0(LiveData liveData, Observer observer) {
        this.d = liveData;
        this.a = observer;
    }

    public final void b(boolean z) {
        if (z == this.b) {
            return;
        }
        this.b = z;
        int i = z ? 1 : -1;
        LiveData liveData = this.d;
        int i2 = liveData.c;
        liveData.c = i + i2;
        if (!liveData.d) {
            liveData.d = true;
            while (true) {
                try {
                    int i3 = liveData.c;
                    if (i2 == i3) {
                        break;
                    }
                    boolean z2 = i2 == 0 && i3 > 0;
                    boolean z3 = i2 > 0 && i3 == 0;
                    if (z2) {
                        liveData.onActive();
                    } else if (z3) {
                        liveData.onInactive();
                    }
                    i2 = i3;
                } catch (Throwable th) {
                    liveData.d = false;
                    throw th;
                }
            }
            liveData.d = false;
        }
        if (this.b) {
            liveData.c(this);
        }
    }

    public boolean e(LifecycleOwner lifecycleOwner) {
        return false;
    }

    public boolean f() {
        return true;
    }

    public void d() {
    }
}
