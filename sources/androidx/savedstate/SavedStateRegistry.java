package androidx.savedstate;

import android.os.Bundle;
import androidx.tracing.Trace;
import defpackage.im0;
import defpackage.j21;
import defpackage.my1;
import defpackage.pq1;
import defpackage.pw2;
import defpackage.sq1;
import defpackage.wq1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SavedStateRegistry {
    public final sq1 a;
    public a b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface SavedStateProvider {
        Bundle saveState();
    }

    public SavedStateRegistry(sq1 sq1Var) {
        this.a = sq1Var;
    }

    public final Bundle consumeRestoredStateForKey(String str) {
        Bundle bundle;
        str.getClass();
        sq1 sq1Var = this.a;
        if (!sq1Var.g) {
            my1.k("You can 'consumeRestoredStateForKey' only after the corresponding component has moved to the 'CREATED' state");
            return null;
        }
        Bundle bundle2 = sq1Var.f;
        if (bundle2 == null) {
            return null;
        }
        if (bundle2.containsKey(str)) {
            bundle = bundle2.getBundle(str);
            if (bundle == null) {
                pw2.g(str);
                throw null;
            }
        } else {
            bundle = null;
        }
        bundle2.remove(str);
        if (bundle2.isEmpty()) {
            sq1Var.f = null;
        }
        return bundle;
    }

    public final SavedStateProvider getSavedStateProvider(String str) {
        SavedStateProvider savedStateProvider;
        str.getClass();
        sq1 sq1Var = this.a;
        synchronized (sq1Var.c) {
            savedStateProvider = (SavedStateProvider) sq1Var.d.b(str);
        }
        return savedStateProvider;
    }

    public final boolean isRestored() {
        return this.a.g;
    }

    public final void registerSavedStateProvider(String str, SavedStateProvider savedStateProvider) {
        int iNumberOfTrailingZeros;
        str.getClass();
        savedStateProvider.getClass();
        sq1 sq1Var = this.a;
        synchronized (sq1Var.c) {
            j21 j21Var = sq1Var.d;
            int iHashCode = str.hashCode() * wq1.MurmurHashC1;
            int i = iHashCode ^ (iHashCode << 16);
            int i2 = i & Trace.MAX_TRACE_LABEL_LENGTH;
            int i3 = j21Var._capacity;
            int i4 = (i >>> 7) & i3;
            int i5 = 0;
            loop0: while (true) {
                long[] jArr = j21Var.metadata;
                int i6 = i4 >> 3;
                int i7 = (i4 & 7) << 3;
                long j = ((jArr[i6 + 1] << (64 - i7)) & ((-i7) >> 63)) | (jArr[i6] >>> i7);
                long j2 = (((long) i2) * wq1.BitmaskLsb) ^ j;
                for (long j3 = (~j2) & (j2 - wq1.BitmaskLsb) & (-9187201950435737472L); j3 != 0; j3 &= j3 - 1) {
                    iNumberOfTrailingZeros = ((Long.numberOfTrailingZeros(j3) >> 3) + i4) & i3;
                    if (im0.c(j21Var.keys[iNumberOfTrailingZeros], str)) {
                        break loop0;
                    }
                }
                if ((j & ((~j) << 6) & (-9187201950435737472L)) != 0) {
                    iNumberOfTrailingZeros = -1;
                    break;
                } else {
                    i5 += 8;
                    i4 = (i4 + i5) & i3;
                }
            }
            if (iNumberOfTrailingZeros >= 0) {
                throw new IllegalArgumentException("SavedStateProvider with the given key is already registered");
            }
            sq1Var.d.f(str, savedStateProvider);
        }
    }

    public final void runOnNextRecreation(Class<? extends pq1> cls) {
        cls.getClass();
        if (!this.a.h) {
            my1.k("Can not perform this action after onSaveInstanceState");
            return;
        }
        a aVar = this.b;
        if (aVar == null) {
            aVar = new a(this);
        }
        this.b = aVar;
        try {
            cls.getDeclaredConstructor(null);
            a aVar2 = this.b;
            if (aVar2 != null) {
                aVar2.a.add(cls.getName());
            }
        } catch (NoSuchMethodException e) {
            throw new IllegalArgumentException("Class " + cls.getSimpleName() + " must have default constructor in order to be automatically recreated", e);
        }
    }

    public final void unregisterSavedStateProvider(String str) {
        str.getClass();
        sq1 sq1Var = this.a;
        synchronized (sq1Var.c) {
        }
    }
}
