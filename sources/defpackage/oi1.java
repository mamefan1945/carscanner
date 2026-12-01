package defpackage;

import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.os.Handler;
import android.util.AttributeSet;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import androidx.constraintlayout.widget.ConstraintLayout;
import androidx.constraintlayout.widget.ConstraintSet;
import androidx.core.view.ViewCompat;
import com.google.android.material.shape.MaterialShapeDrawable;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Iterator;
import java.util.List;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class oi1 extends ConstraintLayout {
    public final k2 r;
    public int s;
    public final MaterialShapeDrawable t;

    public oi1(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        LayoutInflater.from(context).inflate(hh1.material_radial_view_group, this);
        MaterialShapeDrawable materialShapeDrawable = new MaterialShapeDrawable();
        this.t = materialShapeDrawable;
        materialShapeDrawable.setCornerSize(new pk1(0.5f));
        this.t.setFillColor(ColorStateList.valueOf(-1));
        ViewCompat.setBackground(this, this.t);
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, di1.RadialViewGroup, i, 0);
        this.s = typedArrayObtainStyledAttributes.getDimensionPixelSize(di1.RadialViewGroup_materialCircleRadius, 0);
        this.r = new k2(this, (byte) 22);
        typedArrayObtainStyledAttributes.recycle();
    }

    @Override // android.view.ViewGroup
    public final void addView(View view, int i, ViewGroup.LayoutParams layoutParams) {
        super.addView(view, i, layoutParams);
        if (view.getId() == -1) {
            view.setId(ViewCompat.generateViewId());
        }
        Handler handler = getHandler();
        if (handler != null) {
            k2 k2Var = this.r;
            handler.removeCallbacks(k2Var);
            handler.post(k2Var);
        }
    }

    public void c() {
        ConstraintSet constraintSet = new ConstraintSet();
        constraintSet.clone(this);
        HashMap map = new HashMap();
        for (int i = 0; i < getChildCount(); i++) {
            View childAt = getChildAt(i);
            if (childAt.getId() != pg1.circle_center && !"skip".equals(childAt.getTag())) {
                int i2 = (Integer) childAt.getTag(pg1.material_clock_level);
                if (i2 == null) {
                    i2 = 1;
                }
                if (!map.containsKey(i2)) {
                    map.put(i2, new ArrayList());
                }
                ((List) map.get(i2)).add(childAt);
            }
        }
        for (Map.Entry entry : map.entrySet()) {
            List list = (List) entry.getValue();
            int iIntValue = ((Integer) entry.getKey()).intValue();
            int iRound = this.s;
            if (iIntValue == 2) {
                iRound = Math.round(iRound * 0.66f);
            }
            Iterator it = list.iterator();
            float size = qf.HUE_RED;
            while (it.hasNext()) {
                constraintSet.constrainCircle(((View) it.next()).getId(), pg1.circle_center, iRound, size);
                size += 360.0f / list.size();
            }
        }
        constraintSet.applyTo(this);
    }

    @Override // android.view.View
    public final void onFinishInflate() {
        super.onFinishInflate();
        c();
    }

    @Override // androidx.constraintlayout.widget.ConstraintLayout, android.view.ViewGroup
    public final void onViewRemoved(View view) {
        super.onViewRemoved(view);
        Handler handler = getHandler();
        if (handler != null) {
            k2 k2Var = this.r;
            handler.removeCallbacks(k2Var);
            handler.post(k2Var);
        }
    }

    @Override // android.view.View
    public void setBackgroundColor(int i) {
        this.t.setFillColor(ColorStateList.valueOf(i));
    }

    public void setRadius(int i) {
        this.s = i;
        c();
    }

    public oi1(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, 0);
    }
}
