package defpackage;

import android.os.Bundle;
import androidx.lifecycle.Lifecycle;
import androidx.savedstate.SavedStateRegistry;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rq1 {
    public static final qq1 Companion = new qq1();
    public final sq1 a;
    public final SavedStateRegistry b;

    public rq1(sq1 sq1Var) {
        this.a = sq1Var;
        this.b = new SavedStateRegistry(sq1Var);
    }

    public final void a(Bundle bundle) {
        sq1 sq1Var = this.a;
        tq1 tq1Var = sq1Var.a;
        if (!sq1Var.e) {
            sq1Var.a();
        }
        if (tq1Var.getLifecycle().getCurrentState().isAtLeast(Lifecycle.State.STARTED)) {
            oc1.a(tq1Var.getLifecycle().getCurrentState(), "performRestore cannot be called when owner is ");
            return;
        }
        if (sq1Var.g) {
            my1.k("SavedStateRegistry was already restored.");
            return;
        }
        Bundle bundle2 = null;
        if (bundle != null && bundle.containsKey("androidx.lifecycle.BundlableSavedStateRegistry.key")) {
            Bundle bundle3 = bundle.getBundle("androidx.lifecycle.BundlableSavedStateRegistry.key");
            if (bundle3 == null) {
                pw2.g("androidx.lifecycle.BundlableSavedStateRegistry.key");
                throw null;
            }
            bundle2 = bundle3;
        }
        sq1Var.f = bundle2;
        sq1Var.g = true;
    }

    /* JADX WARN: Code duplicated, block: B:22:0x0074 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:23:0x0076 A[LOOP:0: B:10:0x002e->B:23:0x0076, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:34:0x0079 A[EDGE_INSN: B:34:0x0079->B:24:0x0079 BREAK  A[LOOP:0: B:10:0x002e->B:23:0x0076], SYNTHETIC] */
    public final void b(Bundle bundle) {
        sq1 sq1Var = this.a;
        z40.INSTANCE.getClass();
        Bundle bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
        Bundle bundle2 = sq1Var.f;
        if (bundle2 != null) {
            bundleA.putAll(bundle2);
        }
        synchronized (sq1Var.c) {
            j21 j21Var = sq1Var.d;
            Object[] objArr = j21Var.keys;
            Object[] objArr2 = j21Var.values;
            long[] jArr = j21Var.metadata;
            int length = jArr.length - 2;
            if (length >= 0) {
                int i = 0;
                while (true) {
                    long j = jArr[i];
                    if ((((~j) << 7) & j & (-9187201950435737472L)) == -9187201950435737472L) {
                        if (i != length) {
                            break;
                            break;
                        }
                        i++;
                    } else {
                        int i2 = 8 - ((~(i - length)) >>> 31);
                        for (int i3 = 0; i3 < i2; i3++) {
                            if ((255 & j) < 128) {
                                int i4 = (i << 3) + i3;
                                String str = (String) objArr[i4];
                                Bundle bundleSaveState = ((SavedStateRegistry.SavedStateProvider) objArr2[i4]).saveState();
                                str.getClass();
                                bundleSaveState.getClass();
                                bundleA.putBundle(str, bundleSaveState);
                            }
                            j >>= 8;
                        }
                        if (i2 != 8) {
                            break;
                        } else if (i != length) {
                            break;
                        } else {
                            i++;
                        }
                    }
                }
            }
        }
        if (bundleA.isEmpty()) {
            return;
        }
        bundle.putBundle("androidx.lifecycle.BundlableSavedStateRegistry.key", bundleA);
    }
}
