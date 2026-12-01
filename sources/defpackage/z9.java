package defpackage;

import android.graphics.Typeface;
import android.os.Bundle;
import android.view.View;
import android.widget.TextView;
import com.google.android.material.bottomsheet.BottomSheetBehavior;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class z9 implements Runnable {
    public final /* synthetic */ byte a;
    public final int b;
    public final Object c;
    public final /* synthetic */ Object d;

    public z9(TextView textView, Typeface typeface, int i) {
        this.a = (byte) 0;
        this.c = textView;
        this.d = typeface;
        this.b = i;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        Object obj = this.c;
        int i = this.b;
        Object obj2 = this.d;
        switch (b) {
            case 0:
                ((TextView) obj).setTypeface((Typeface) obj2, i);
                break;
            case 1:
                int i2 = BottomSheetBehavior.STATE_DRAGGING;
                ((BottomSheetBehavior) obj2).l((View) obj, i, false);
                break;
            case 2:
                ((su) obj2).b.onNavigationEvent(i, (Bundle) obj);
                break;
            default:
                ((vl1) obj2).a(i, (Bundle) obj);
                break;
        }
    }

    public /* synthetic */ z9(Object obj, int i, Bundle bundle, byte b) {
        this.a = b;
        this.d = obj;
        this.b = i;
        this.c = bundle;
    }

    public z9(BottomSheetBehavior bottomSheetBehavior, View view, int i) {
        this.a = (byte) 1;
        this.d = bottomSheetBehavior;
        this.c = view;
        this.b = i;
    }
}
