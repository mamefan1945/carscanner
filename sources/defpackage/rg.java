package defpackage;

import android.view.View;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import androidx.core.view.ViewCompat;
import com.google.android.material.bottomsheet.BottomSheetBehavior;
import com.google.android.material.sidesheet.SideSheetBehavior;
import java.lang.ref.WeakReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rg {
    public final /* synthetic */ byte a;
    public int b;
    public boolean c;
    public final Runnable d;
    public final /* synthetic */ CoordinatorLayout.Behavior e;

    public rg(SideSheetBehavior sideSheetBehavior) {
        this.a = (byte) 1;
        this.e = sideSheetBehavior;
        this.d = new k2(this, (byte) 24);
    }

    public final void a(int i) {
        byte b = this.a;
        Runnable runnable = this.d;
        CoordinatorLayout.Behavior behavior = this.e;
        switch (b) {
            case 0:
                BottomSheetBehavior bottomSheetBehavior = (BottomSheetBehavior) behavior;
                WeakReference weakReference = bottomSheetBehavior.W;
                if (weakReference != null && weakReference.get() != null) {
                    this.b = i;
                    if (!this.c) {
                        ViewCompat.postOnAnimation((View) bottomSheetBehavior.W.get(), (h2) runnable);
                        this.c = true;
                    }
                    break;
                }
                break;
            default:
                SideSheetBehavior sideSheetBehavior = (SideSheetBehavior) behavior;
                WeakReference weakReference2 = sideSheetBehavior.p;
                if (weakReference2 != null && weakReference2.get() != null) {
                    this.b = i;
                    if (!this.c) {
                        ViewCompat.postOnAnimation((View) sideSheetBehavior.p.get(), (k2) runnable);
                        this.c = true;
                    }
                    break;
                }
                break;
        }
    }

    public rg(BottomSheetBehavior bottomSheetBehavior) {
        this.a = (byte) 0;
        this.e = bottomSheetBehavior;
        this.d = new h2(this, (byte) 3);
    }
}
