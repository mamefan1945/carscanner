package androidx.constraintlayout.helper.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.util.AttributeSet;
import android.util.SparseArray;
import android.view.View;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import androidx.constraintlayout.core.widgets.HelperWidget;
import androidx.constraintlayout.widget.ConstraintLayout;
import androidx.constraintlayout.widget.ConstraintSet;
import androidx.constraintlayout.widget.VirtualLayout;
import defpackage.gi1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Flow extends VirtualLayout {
    public static final int CHAIN_PACKED = 2;
    public static final int CHAIN_SPREAD = 0;
    public static final int CHAIN_SPREAD_INSIDE = 1;
    public static final int HORIZONTAL = 0;
    public static final int HORIZONTAL_ALIGN_CENTER = 2;
    public static final int HORIZONTAL_ALIGN_END = 1;
    public static final int HORIZONTAL_ALIGN_START = 0;
    public static final int VERTICAL = 1;
    public static final int VERTICAL_ALIGN_BASELINE = 3;
    public static final int VERTICAL_ALIGN_BOTTOM = 1;
    public static final int VERTICAL_ALIGN_CENTER = 2;
    public static final int VERTICAL_ALIGN_TOP = 0;
    public static final int WRAP_ALIGNED = 2;
    public static final int WRAP_CHAIN = 1;
    public static final int WRAP_NONE = 0;
    public androidx.constraintlayout.core.widgets.Flow d;

    public Flow(Context context) {
        super(context);
    }

    @Override // androidx.constraintlayout.widget.VirtualLayout, androidx.constraintlayout.widget.ConstraintHelper
    public final void init(AttributeSet attributeSet) {
        super.init(attributeSet);
        this.d = new androidx.constraintlayout.core.widgets.Flow();
        if (attributeSet != null) {
            TypedArray typedArrayObtainStyledAttributes = getContext().obtainStyledAttributes(attributeSet, gi1.ConstraintLayout_Layout);
            int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
            for (int i = 0; i < indexCount; i++) {
                int index = typedArrayObtainStyledAttributes.getIndex(i);
                if (index == gi1.ConstraintLayout_Layout_android_orientation) {
                    this.d.setOrientation(typedArrayObtainStyledAttributes.getInt(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_android_padding) {
                    this.d.setPadding(typedArrayObtainStyledAttributes.getDimensionPixelSize(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_android_paddingStart) {
                    this.d.setPaddingStart(typedArrayObtainStyledAttributes.getDimensionPixelSize(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_android_paddingEnd) {
                    this.d.setPaddingEnd(typedArrayObtainStyledAttributes.getDimensionPixelSize(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_android_paddingLeft) {
                    this.d.setPaddingLeft(typedArrayObtainStyledAttributes.getDimensionPixelSize(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_android_paddingTop) {
                    this.d.setPaddingTop(typedArrayObtainStyledAttributes.getDimensionPixelSize(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_android_paddingRight) {
                    this.d.setPaddingRight(typedArrayObtainStyledAttributes.getDimensionPixelSize(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_android_paddingBottom) {
                    this.d.setPaddingBottom(typedArrayObtainStyledAttributes.getDimensionPixelSize(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_flow_wrapMode) {
                    this.d.setWrapMode(typedArrayObtainStyledAttributes.getInt(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_flow_horizontalStyle) {
                    this.d.setHorizontalStyle(typedArrayObtainStyledAttributes.getInt(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_flow_verticalStyle) {
                    this.d.setVerticalStyle(typedArrayObtainStyledAttributes.getInt(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_flow_firstHorizontalStyle) {
                    this.d.setFirstHorizontalStyle(typedArrayObtainStyledAttributes.getInt(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_flow_lastHorizontalStyle) {
                    this.d.setLastHorizontalStyle(typedArrayObtainStyledAttributes.getInt(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_flow_firstVerticalStyle) {
                    this.d.setFirstVerticalStyle(typedArrayObtainStyledAttributes.getInt(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_flow_lastVerticalStyle) {
                    this.d.setLastVerticalStyle(typedArrayObtainStyledAttributes.getInt(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_flow_horizontalBias) {
                    this.d.setHorizontalBias(typedArrayObtainStyledAttributes.getFloat(index, 0.5f));
                } else if (index == gi1.ConstraintLayout_Layout_flow_firstHorizontalBias) {
                    this.d.setFirstHorizontalBias(typedArrayObtainStyledAttributes.getFloat(index, 0.5f));
                } else if (index == gi1.ConstraintLayout_Layout_flow_lastHorizontalBias) {
                    this.d.setLastHorizontalBias(typedArrayObtainStyledAttributes.getFloat(index, 0.5f));
                } else if (index == gi1.ConstraintLayout_Layout_flow_firstVerticalBias) {
                    this.d.setFirstVerticalBias(typedArrayObtainStyledAttributes.getFloat(index, 0.5f));
                } else if (index == gi1.ConstraintLayout_Layout_flow_lastVerticalBias) {
                    this.d.setLastVerticalBias(typedArrayObtainStyledAttributes.getFloat(index, 0.5f));
                } else if (index == gi1.ConstraintLayout_Layout_flow_verticalBias) {
                    this.d.setVerticalBias(typedArrayObtainStyledAttributes.getFloat(index, 0.5f));
                } else if (index == gi1.ConstraintLayout_Layout_flow_horizontalAlign) {
                    this.d.setHorizontalAlign(typedArrayObtainStyledAttributes.getInt(index, 2));
                } else if (index == gi1.ConstraintLayout_Layout_flow_verticalAlign) {
                    this.d.setVerticalAlign(typedArrayObtainStyledAttributes.getInt(index, 2));
                } else if (index == gi1.ConstraintLayout_Layout_flow_horizontalGap) {
                    this.d.setHorizontalGap(typedArrayObtainStyledAttributes.getDimensionPixelSize(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_flow_verticalGap) {
                    this.d.setVerticalGap(typedArrayObtainStyledAttributes.getDimensionPixelSize(index, 0));
                } else if (index == gi1.ConstraintLayout_Layout_flow_maxElementsWrap) {
                    this.d.setMaxElementsWrap(typedArrayObtainStyledAttributes.getInt(index, -1));
                }
            }
            typedArrayObtainStyledAttributes.recycle();
        }
        this.mHelperWidget = this.d;
        validateParams();
    }

    @Override // androidx.constraintlayout.widget.ConstraintHelper
    public final void loadParameters(ConstraintSet.Constraint constraint, HelperWidget helperWidget, ConstraintLayout.LayoutParams layoutParams, SparseArray sparseArray) {
        super.loadParameters(constraint, helperWidget, layoutParams, sparseArray);
        if (helperWidget instanceof androidx.constraintlayout.core.widgets.Flow) {
            androidx.constraintlayout.core.widgets.Flow flow = (androidx.constraintlayout.core.widgets.Flow) helperWidget;
            int i = layoutParams.orientation;
            if (i != -1) {
                flow.setOrientation(i);
            }
        }
    }

    @Override // androidx.constraintlayout.widget.VirtualLayout
    public final void onMeasure(androidx.constraintlayout.core.widgets.VirtualLayout virtualLayout, int i, int i2) {
        int mode = View.MeasureSpec.getMode(i);
        int size = View.MeasureSpec.getSize(i);
        int mode2 = View.MeasureSpec.getMode(i2);
        int size2 = View.MeasureSpec.getSize(i2);
        if (virtualLayout == null) {
            setMeasuredDimension(0, 0);
        } else {
            virtualLayout.measure(mode, size, mode2, size2);
            setMeasuredDimension(virtualLayout.getMeasuredWidth(), virtualLayout.getMeasuredHeight());
        }
    }

    @Override // androidx.constraintlayout.widget.ConstraintHelper
    public final void resolveRtl(ConstraintWidget constraintWidget, boolean z) {
        this.d.applyRtl(z);
    }

    public void setFirstHorizontalBias(float f) {
        this.d.setFirstHorizontalBias(f);
        requestLayout();
    }

    public void setFirstHorizontalStyle(int i) {
        this.d.setFirstHorizontalStyle(i);
        requestLayout();
    }

    public void setFirstVerticalBias(float f) {
        this.d.setFirstVerticalBias(f);
        requestLayout();
    }

    public void setFirstVerticalStyle(int i) {
        this.d.setFirstVerticalStyle(i);
        requestLayout();
    }

    public void setHorizontalAlign(int i) {
        this.d.setHorizontalAlign(i);
        requestLayout();
    }

    public void setHorizontalBias(float f) {
        this.d.setHorizontalBias(f);
        requestLayout();
    }

    public void setHorizontalGap(int i) {
        this.d.setHorizontalGap(i);
        requestLayout();
    }

    public void setHorizontalStyle(int i) {
        this.d.setHorizontalStyle(i);
        requestLayout();
    }

    public void setLastHorizontalBias(float f) {
        this.d.setLastHorizontalBias(f);
        requestLayout();
    }

    public void setLastHorizontalStyle(int i) {
        this.d.setLastHorizontalStyle(i);
        requestLayout();
    }

    public void setLastVerticalBias(float f) {
        this.d.setLastVerticalBias(f);
        requestLayout();
    }

    public void setLastVerticalStyle(int i) {
        this.d.setLastVerticalStyle(i);
        requestLayout();
    }

    public void setMaxElementsWrap(int i) {
        this.d.setMaxElementsWrap(i);
        requestLayout();
    }

    public void setOrientation(int i) {
        this.d.setOrientation(i);
        requestLayout();
    }

    public void setPadding(int i) {
        this.d.setPadding(i);
        requestLayout();
    }

    public void setPaddingBottom(int i) {
        this.d.setPaddingBottom(i);
        requestLayout();
    }

    public void setPaddingLeft(int i) {
        this.d.setPaddingLeft(i);
        requestLayout();
    }

    public void setPaddingRight(int i) {
        this.d.setPaddingRight(i);
        requestLayout();
    }

    public void setPaddingTop(int i) {
        this.d.setPaddingTop(i);
        requestLayout();
    }

    public void setVerticalAlign(int i) {
        this.d.setVerticalAlign(i);
        requestLayout();
    }

    public void setVerticalBias(float f) {
        this.d.setVerticalBias(f);
        requestLayout();
    }

    public void setVerticalGap(int i) {
        this.d.setVerticalGap(i);
        requestLayout();
    }

    public void setVerticalStyle(int i) {
        this.d.setVerticalStyle(i);
        requestLayout();
    }

    public void setWrapMode(int i) {
        this.d.setWrapMode(i);
        requestLayout();
    }

    public Flow(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
    }

    public Flow(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
    }

    @Override // androidx.constraintlayout.widget.ConstraintHelper, android.view.View
    public final void onMeasure(int i, int i2) {
        onMeasure(this.d, i, i2);
    }
}
