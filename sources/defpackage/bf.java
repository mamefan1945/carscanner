package defpackage;

import android.graphics.Rect;
import android.os.Bundle;
import android.widget.SeekBar;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import java.util.ArrayList;
import java.util.List;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bf extends q70 {
    public final ef n;
    public final Rect o;

    public bf(ef efVar) {
        super(efVar);
        this.o = new Rect();
        this.n = efVar;
    }

    @Override // defpackage.q70
    public final int e(float f, float f2) {
        int i = 0;
        while (true) {
            ef efVar = this.n;
            if (i >= efVar.getValues().size()) {
                return -1;
            }
            Rect rect = this.o;
            efVar.t(i, rect);
            if (rect.contains((int) f, (int) f2)) {
                return i;
            }
            i++;
        }
    }

    @Override // defpackage.q70
    public final void f(ArrayList arrayList) {
        for (int i = 0; i < this.n.getValues().size(); i++) {
            arrayList.add(Integer.valueOf(i));
        }
    }

    @Override // defpackage.q70
    public final boolean j(int i, int i2, Bundle bundle) {
        ef efVar = this.n;
        if (!efVar.isEnabled()) {
            return false;
        }
        if (i2 != 4096 && i2 != 8192) {
            if (i2 != 16908349 || bundle == null || !bundle.containsKey(AccessibilityNodeInfoCompat.ACTION_ARGUMENT_PROGRESS_VALUE)) {
                return false;
            }
            float f = bundle.getFloat(AccessibilityNodeInfoCompat.ACTION_ARGUMENT_PROGRESS_VALUE);
            int i3 = ef.v0;
            if (!efVar.r(i, f)) {
                return false;
            }
            efVar.u();
            efVar.postInvalidate();
            g(i);
            return true;
        }
        int i4 = ef.v0;
        float fRound = efVar.W;
        if (fRound == qf.HUE_RED) {
            fRound = 1.0f;
        }
        float f2 = (efVar.S - efVar.R) / fRound;
        if (f2 > 20.0f) {
            fRound *= Math.round(f2 / 20.0f);
        }
        if (i2 == 8192) {
            fRound = -fRound;
        }
        if (efVar.l()) {
            fRound = -fRound;
        }
        if (!efVar.r(i, y23.h(efVar.getValues().get(i).floatValue() + fRound, efVar.getValueFrom(), efVar.getValueTo()))) {
            return false;
        }
        efVar.u();
        efVar.postInvalidate();
        g(i);
        return true;
    }

    @Override // defpackage.q70
    public final void l(AccessibilityNodeInfoCompat accessibilityNodeInfoCompat, int i) {
        String string;
        accessibilityNodeInfoCompat.addAction(AccessibilityNodeInfoCompat.AccessibilityActionCompat.ACTION_SET_PROGRESS);
        ef efVar = this.n;
        List<Float> values = efVar.getValues();
        float fFloatValue = values.get(i).floatValue();
        float valueFrom = efVar.getValueFrom();
        float valueTo = efVar.getValueTo();
        if (efVar.isEnabled()) {
            if (fFloatValue > valueFrom) {
                accessibilityNodeInfoCompat.addAction(8192);
            }
            if (fFloatValue < valueTo) {
                accessibilityNodeInfoCompat.addAction(4096);
            }
        }
        accessibilityNodeInfoCompat.setRangeInfo(AccessibilityNodeInfoCompat.RangeInfoCompat.obtain(1, valueFrom, valueTo, fFloatValue));
        accessibilityNodeInfoCompat.setClassName(SeekBar.class.getName());
        StringBuilder sb = new StringBuilder();
        if (efVar.getContentDescription() != null) {
            sb.append(efVar.getContentDescription());
            sb.append(",");
        }
        String strG = efVar.g(fFloatValue);
        String string2 = efVar.getContext().getString(qh1.material_slider_value);
        if (values.size() > 1) {
            if (i == efVar.getValues().size() - 1) {
                string = efVar.getContext().getString(qh1.material_slider_range_end);
            } else {
                string = i == 0 ? efVar.getContext().getString(qh1.material_slider_range_start) : "";
            }
            string2 = string;
        }
        Locale locale = Locale.US;
        sb.append(string2 + ", " + strG);
        accessibilityNodeInfoCompat.setContentDescription(sb.toString());
        Rect rect = this.o;
        efVar.t(i, rect);
        accessibilityNodeInfoCompat.setBoundsInParent(rect);
    }
}
