package androidx.appcompat.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.Canvas;
import android.graphics.drawable.Drawable;
import android.util.AttributeSet;
import android.view.Gravity;
import android.view.View;
import android.view.ViewGroup;
import android.view.accessibility.AccessibilityEvent;
import android.view.accessibility.AccessibilityNodeInfo;
import android.widget.LinearLayout;
import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;
import androidx.core.view.ViewCompat;
import androidx.work.WorkInfo;
import defpackage.a32;
import defpackage.ni1;
import defpackage.qf;
import defpackage.t31;
import defpackage.wd2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LinearLayoutCompat extends ViewGroup {
    private static final String ACCESSIBILITY_CLASS_NAME = "androidx.appcompat.widget.LinearLayoutCompat";
    public static final int HORIZONTAL = 0;
    private static final int INDEX_BOTTOM = 2;
    private static final int INDEX_CENTER_VERTICAL = 0;
    private static final int INDEX_FILL = 3;
    private static final int INDEX_TOP = 1;
    public static final int SHOW_DIVIDER_BEGINNING = 1;
    public static final int SHOW_DIVIDER_END = 4;
    public static final int SHOW_DIVIDER_MIDDLE = 2;
    public static final int SHOW_DIVIDER_NONE = 0;
    public static final int VERTICAL = 1;
    private static final int VERTICAL_GRAVITY_COUNT = 4;
    private boolean mBaselineAligned;
    private int mBaselineAlignedChildIndex;
    private int mBaselineChildTop;
    private Drawable mDivider;
    private int mDividerHeight;
    private int mDividerPadding;
    private int mDividerWidth;
    private int mGravity;
    private int[] mMaxAscent;
    private int[] mMaxDescent;
    private int mOrientation;
    private int mShowDividers;
    private int mTotalLength;
    private boolean mUseLargestChild;
    private float mWeightSum;

    public LinearLayoutCompat(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        this.mBaselineAligned = true;
        this.mBaselineAlignedChildIndex = -1;
        this.mBaselineChildTop = 0;
        this.mGravity = 8388659;
        int[] iArr = ni1.LinearLayoutCompat;
        a32 a32VarF = a32.f(context, attributeSet, iArr, i);
        ViewCompat.saveAttributeDataForStyleable(this, context, iArr, attributeSet, a32VarF.b, i, 0);
        int i2 = ni1.LinearLayoutCompat_android_orientation;
        TypedArray typedArray = a32VarF.b;
        int i3 = typedArray.getInt(i2, -1);
        if (i3 >= 0) {
            setOrientation(i3);
        }
        int i4 = typedArray.getInt(ni1.LinearLayoutCompat_android_gravity, -1);
        if (i4 >= 0) {
            setGravity(i4);
        }
        boolean z = typedArray.getBoolean(ni1.LinearLayoutCompat_android_baselineAligned, true);
        if (!z) {
            setBaselineAligned(z);
        }
        this.mWeightSum = typedArray.getFloat(ni1.LinearLayoutCompat_android_weightSum, -1.0f);
        this.mBaselineAlignedChildIndex = typedArray.getInt(ni1.LinearLayoutCompat_android_baselineAlignedChildIndex, -1);
        this.mUseLargestChild = typedArray.getBoolean(ni1.LinearLayoutCompat_measureWithLargestChild, false);
        setDividerDrawable(a32VarF.b(ni1.LinearLayoutCompat_divider));
        this.mShowDividers = typedArray.getInt(ni1.LinearLayoutCompat_showDividers, 0);
        this.mDividerPadding = typedArray.getDimensionPixelSize(ni1.LinearLayoutCompat_dividerPadding, 0);
        a32VarF.g();
    }

    private void setChildFrame(View view, int i, int i2, int i3, int i4) {
        view.layout(i, i2, i3 + i, i4 + i2);
    }

    @Override // android.view.ViewGroup
    public boolean checkLayoutParams(ViewGroup.LayoutParams layoutParams) {
        return layoutParams instanceof LayoutParams;
    }

    public void drawDividersHorizontal(Canvas canvas) {
        int right;
        int left;
        int i;
        int virtualChildCount = getVirtualChildCount();
        boolean z = wd2.a;
        boolean z2 = getLayoutDirection() == 1;
        for (int i2 = 0; i2 < virtualChildCount; i2++) {
            View virtualChildAt = getVirtualChildAt(i2);
            if (virtualChildAt != null && virtualChildAt.getVisibility() != 8 && hasDividerBeforeChildAt(i2)) {
                LayoutParams layoutParams = (LayoutParams) virtualChildAt.getLayoutParams();
                drawVerticalDivider(canvas, z2 ? virtualChildAt.getRight() + ((LinearLayout.LayoutParams) layoutParams).rightMargin : (virtualChildAt.getLeft() - ((LinearLayout.LayoutParams) layoutParams).leftMargin) - this.mDividerWidth);
            }
        }
        if (hasDividerBeforeChildAt(virtualChildCount)) {
            View virtualChildAt2 = getVirtualChildAt(virtualChildCount - 1);
            if (virtualChildAt2 != null) {
                LayoutParams layoutParams2 = (LayoutParams) virtualChildAt2.getLayoutParams();
                if (z2) {
                    left = virtualChildAt2.getLeft() - ((LinearLayout.LayoutParams) layoutParams2).leftMargin;
                    i = this.mDividerWidth;
                    right = left - i;
                } else {
                    right = virtualChildAt2.getRight() + ((LinearLayout.LayoutParams) layoutParams2).rightMargin;
                }
            } else if (z2) {
                right = getPaddingLeft();
            } else {
                left = getWidth() - getPaddingRight();
                i = this.mDividerWidth;
                right = left - i;
            }
            drawVerticalDivider(canvas, right);
        }
    }

    public void drawDividersVertical(Canvas canvas) {
        int virtualChildCount = getVirtualChildCount();
        for (int i = 0; i < virtualChildCount; i++) {
            View virtualChildAt = getVirtualChildAt(i);
            if (virtualChildAt != null && virtualChildAt.getVisibility() != 8 && hasDividerBeforeChildAt(i)) {
                drawHorizontalDivider(canvas, (virtualChildAt.getTop() - ((LinearLayout.LayoutParams) ((LayoutParams) virtualChildAt.getLayoutParams())).topMargin) - this.mDividerHeight);
            }
        }
        if (hasDividerBeforeChildAt(virtualChildCount)) {
            View virtualChildAt2 = getVirtualChildAt(virtualChildCount - 1);
            drawHorizontalDivider(canvas, virtualChildAt2 == null ? (getHeight() - getPaddingBottom()) - this.mDividerHeight : virtualChildAt2.getBottom() + ((LinearLayout.LayoutParams) ((LayoutParams) virtualChildAt2.getLayoutParams())).bottomMargin);
        }
    }

    public void drawHorizontalDivider(Canvas canvas, int i) {
        this.mDivider.setBounds(getPaddingLeft() + this.mDividerPadding, i, (getWidth() - getPaddingRight()) - this.mDividerPadding, this.mDividerHeight + i);
        this.mDivider.draw(canvas);
    }

    public void drawVerticalDivider(Canvas canvas, int i) {
        this.mDivider.setBounds(i, getPaddingTop() + this.mDividerPadding, this.mDividerWidth + i, (getHeight() - getPaddingBottom()) - this.mDividerPadding);
        this.mDivider.draw(canvas);
    }

    @Override // android.view.ViewGroup
    public LayoutParams generateDefaultLayoutParams() {
        int i = this.mOrientation;
        if (i == 0) {
            return new LayoutParams(-2, -2);
        }
        if (i == 1) {
            return new LayoutParams(-1, -2);
        }
        return null;
    }

    @Override // android.view.ViewGroup
    public LayoutParams generateLayoutParams(ViewGroup.LayoutParams layoutParams) {
        if (layoutParams instanceof LayoutParams) {
            return new LayoutParams((ViewGroup.MarginLayoutParams) layoutParams);
        }
        return layoutParams instanceof ViewGroup.MarginLayoutParams ? new LayoutParams((ViewGroup.MarginLayoutParams) layoutParams) : new LayoutParams(layoutParams);
    }

    @Override // android.view.View
    public int getBaseline() {
        int i;
        if (this.mBaselineAlignedChildIndex < 0) {
            return super.getBaseline();
        }
        int childCount = getChildCount();
        int i2 = this.mBaselineAlignedChildIndex;
        if (childCount <= i2) {
            t31.b("mBaselineAlignedChildIndex of LinearLayout set to an index that is out of bounds.");
            return 0;
        }
        View childAt = getChildAt(i2);
        int baseline = childAt.getBaseline();
        if (baseline == -1) {
            if (this.mBaselineAlignedChildIndex == 0) {
                return -1;
            }
            t31.b("mBaselineAlignedChildIndex of LinearLayout points to a View that doesn't know how to get its baseline.");
            return 0;
        }
        int bottom = this.mBaselineChildTop;
        if (this.mOrientation == 1 && (i = this.mGravity & 112) != 48) {
            if (i == 16) {
                bottom += ((((getBottom() - getTop()) - getPaddingTop()) - getPaddingBottom()) - this.mTotalLength) / 2;
            } else if (i == 80) {
                bottom = ((getBottom() - getTop()) - getPaddingBottom()) - this.mTotalLength;
            }
        }
        return bottom + ((LinearLayout.LayoutParams) ((LayoutParams) childAt.getLayoutParams())).topMargin + baseline;
    }

    public int getBaselineAlignedChildIndex() {
        return this.mBaselineAlignedChildIndex;
    }

    public int getChildrenSkipCount(View view, int i) {
        return 0;
    }

    public Drawable getDividerDrawable() {
        return this.mDivider;
    }

    public int getDividerPadding() {
        return this.mDividerPadding;
    }

    public int getDividerWidth() {
        return this.mDividerWidth;
    }

    public int getGravity() {
        return this.mGravity;
    }

    public int getLocationOffset(View view) {
        return 0;
    }

    public int getNextLocationOffset(View view) {
        return 0;
    }

    public int getOrientation() {
        return this.mOrientation;
    }

    public int getShowDividers() {
        return this.mShowDividers;
    }

    public View getVirtualChildAt(int i) {
        return getChildAt(i);
    }

    public int getVirtualChildCount() {
        return getChildCount();
    }

    public float getWeightSum() {
        return this.mWeightSum;
    }

    public boolean hasDividerBeforeChildAt(int i) {
        if (i == 0) {
            return (this.mShowDividers & 1) != 0;
        }
        int childCount = getChildCount();
        int i2 = this.mShowDividers;
        if (i == childCount) {
            return (i2 & 4) != 0;
        }
        if ((i2 & 2) != 0) {
            for (int i3 = i - 1; i3 >= 0; i3--) {
                if (getChildAt(i3).getVisibility() != 8) {
                    return true;
                }
            }
        }
        return false;
    }

    public boolean isBaselineAligned() {
        return this.mBaselineAligned;
    }

    public boolean isMeasureWithLargestChildEnabled() {
        return this.mUseLargestChild;
    }

    /* JADX WARN: Code duplicated, block: B:32:0x00be  */
    /* JADX WARN: Code duplicated, block: B:35:0x00c7  */
    /* JADX WARN: Code duplicated, block: B:37:0x00cb  */
    /* JADX WARN: Code duplicated, block: B:39:0x00cf  */
    /* JADX WARN: Code duplicated, block: B:40:0x00d2  */
    /* JADX WARN: Code duplicated, block: B:42:0x00da  */
    /* JADX WARN: Code duplicated, block: B:44:0x00e6  */
    /* JADX WARN: Code duplicated, block: B:46:0x00ec  */
    /* JADX WARN: Code duplicated, block: B:47:0x00f3  */
    /* JADX WARN: Code duplicated, block: B:50:0x0105  */
    /* JADX WARN: Code duplicated, block: B:51:0x010a  */
    public void layoutHorizontal(int i, int i2, int i3, int i4) {
        int paddingLeft;
        int i5;
        int i6;
        char c;
        char c2;
        int i7;
        int childrenSkipCount;
        int i8;
        int baseline;
        int i9;
        int i10;
        int i11;
        int measuredHeight;
        int i12;
        boolean z = wd2.a;
        char c3 = 1;
        boolean z2 = getLayoutDirection() == 1;
        int paddingTop = getPaddingTop();
        int i13 = i4 - i2;
        int paddingBottom = i13 - getPaddingBottom();
        int paddingBottom2 = (i13 - paddingTop) - getPaddingBottom();
        int virtualChildCount = getVirtualChildCount();
        int i14 = this.mGravity;
        int i15 = i14 & 112;
        boolean z3 = this.mBaselineAligned;
        int[] iArr = this.mMaxAscent;
        int[] iArr2 = this.mMaxDescent;
        int absoluteGravity = Gravity.getAbsoluteGravity(8388615 & i14, getLayoutDirection());
        char c4 = 2;
        if (absoluteGravity != 1) {
            paddingLeft = absoluteGravity != 5 ? getPaddingLeft() : ((getPaddingLeft() + i3) - i) - this.mTotalLength;
        } else {
            paddingLeft = getPaddingLeft() + (((i3 - i) - this.mTotalLength) / 2);
        }
        if (z2) {
            i5 = virtualChildCount - 1;
            i6 = -1;
        } else {
            i5 = 0;
            i6 = 1;
        }
        int i16 = 0;
        while (i16 < virtualChildCount) {
            int i17 = (i6 * i16) + i5;
            int i18 = i16;
            View virtualChildAt = getVirtualChildAt(i17);
            if (virtualChildAt == null) {
                paddingLeft = measureNullChild(i17) + paddingLeft;
                childrenSkipCount = i18;
                c = c3;
                i7 = paddingTop;
                c2 = c4;
            } else {
                c = c3;
                c2 = c4;
                if (virtualChildAt.getVisibility() != 8) {
                    int measuredWidth = virtualChildAt.getMeasuredWidth();
                    int measuredHeight2 = virtualChildAt.getMeasuredHeight();
                    LayoutParams layoutParams = (LayoutParams) virtualChildAt.getLayoutParams();
                    int i19 = paddingLeft;
                    if (z3) {
                        i8 = measuredHeight2;
                        baseline = ((LinearLayout.LayoutParams) layoutParams).height != -1 ? virtualChildAt.getBaseline() : -1;
                        i9 = ((LinearLayout.LayoutParams) layoutParams).gravity;
                        if (i9 < 0) {
                            i9 = i15;
                        }
                        i10 = i9 & 112;
                        if (i10 != 16) {
                            if (i10 != 48) {
                                i11 = ((LinearLayout.LayoutParams) layoutParams).topMargin + paddingTop;
                                if (baseline != -1) {
                                    i11 = (iArr[c] - baseline) + i11;
                                }
                            } else if (i10 != 80) {
                                i11 = paddingTop;
                            } else {
                                i11 = (paddingBottom - i8) - ((LinearLayout.LayoutParams) layoutParams).bottomMargin;
                                if (baseline != -1) {
                                    measuredHeight = iArr2[c2] - (virtualChildAt.getMeasuredHeight() - baseline);
                                }
                            }
                            if (hasDividerBeforeChildAt(i17)) {
                                i12 = i19 + this.mDividerWidth;
                            } else {
                                i12 = i19;
                            }
                            int i20 = ((LinearLayout.LayoutParams) layoutParams).leftMargin + i12;
                            i7 = paddingTop;
                            setChildFrame(virtualChildAt, getLocationOffset(virtualChildAt) + i20, i11, measuredWidth, i8);
                            paddingLeft = getNextLocationOffset(virtualChildAt) + ((LinearLayout.LayoutParams) layoutParams).rightMargin + measuredWidth + i20;
                            childrenSkipCount = getChildrenSkipCount(virtualChildAt, i17) + i18;
                        } else {
                            i11 = ((paddingBottom2 - i8) / 2) + paddingTop + ((LinearLayout.LayoutParams) layoutParams).topMargin;
                            measuredHeight = ((LinearLayout.LayoutParams) layoutParams).bottomMargin;
                        }
                        i11 -= measuredHeight;
                        if (hasDividerBeforeChildAt(i17)) {
                            i12 = i19 + this.mDividerWidth;
                        } else {
                            i12 = i19;
                        }
                        int i21 = ((LinearLayout.LayoutParams) layoutParams).leftMargin + i12;
                        i7 = paddingTop;
                        setChildFrame(virtualChildAt, getLocationOffset(virtualChildAt) + i21, i11, measuredWidth, i8);
                        paddingLeft = getNextLocationOffset(virtualChildAt) + ((LinearLayout.LayoutParams) layoutParams).rightMargin + measuredWidth + i21;
                        childrenSkipCount = getChildrenSkipCount(virtualChildAt, i17) + i18;
                    } else {
                        i8 = measuredHeight2;
                    }
                    i9 = ((LinearLayout.LayoutParams) layoutParams).gravity;
                    if (i9 < 0) {
                        i9 = i15;
                    }
                    i10 = i9 & 112;
                    if (i10 != 16) {
                        if (i10 != 48) {
                            i11 = ((LinearLayout.LayoutParams) layoutParams).topMargin + paddingTop;
                            if (baseline != -1) {
                                i11 = (iArr[c] - baseline) + i11;
                            }
                        } else if (i10 != 80) {
                            i11 = paddingTop;
                        } else {
                            i11 = (paddingBottom - i8) - ((LinearLayout.LayoutParams) layoutParams).bottomMargin;
                            if (baseline != -1) {
                                measuredHeight = iArr2[c2] - (virtualChildAt.getMeasuredHeight() - baseline);
                            }
                        }
                        if (hasDividerBeforeChildAt(i17)) {
                            i12 = i19 + this.mDividerWidth;
                        } else {
                            i12 = i19;
                        }
                        int i22 = ((LinearLayout.LayoutParams) layoutParams).leftMargin + i12;
                        i7 = paddingTop;
                        setChildFrame(virtualChildAt, getLocationOffset(virtualChildAt) + i22, i11, measuredWidth, i8);
                        paddingLeft = getNextLocationOffset(virtualChildAt) + ((LinearLayout.LayoutParams) layoutParams).rightMargin + measuredWidth + i22;
                        childrenSkipCount = getChildrenSkipCount(virtualChildAt, i17) + i18;
                    } else {
                        i11 = ((paddingBottom2 - i8) / 2) + paddingTop + ((LinearLayout.LayoutParams) layoutParams).topMargin;
                        measuredHeight = ((LinearLayout.LayoutParams) layoutParams).bottomMargin;
                    }
                    i11 -= measuredHeight;
                    if (hasDividerBeforeChildAt(i17)) {
                        i12 = i19 + this.mDividerWidth;
                    } else {
                        i12 = i19;
                    }
                    int i23 = ((LinearLayout.LayoutParams) layoutParams).leftMargin + i12;
                    i7 = paddingTop;
                    setChildFrame(virtualChildAt, getLocationOffset(virtualChildAt) + i23, i11, measuredWidth, i8);
                    paddingLeft = getNextLocationOffset(virtualChildAt) + ((LinearLayout.LayoutParams) layoutParams).rightMargin + measuredWidth + i23;
                    childrenSkipCount = getChildrenSkipCount(virtualChildAt, i17) + i18;
                } else {
                    i7 = paddingTop;
                    childrenSkipCount = i18;
                }
            }
            i16 = childrenSkipCount + 1;
            c4 = c2;
            c3 = c;
            paddingTop = i7;
        }
    }

    /* JADX WARN: Code duplicated, block: B:31:0x009a  */
    public void layoutVertical(int i, int i2, int i3, int i4) {
        int paddingTop;
        int i5;
        int i6;
        int i7;
        LinearLayoutCompat linearLayoutCompat;
        int paddingLeft = getPaddingLeft();
        int i8 = i3 - i;
        int paddingRight = i8 - getPaddingRight();
        int paddingRight2 = (i8 - paddingLeft) - getPaddingRight();
        int virtualChildCount = getVirtualChildCount();
        int i9 = this.mGravity;
        int i10 = i9 & 112;
        int i11 = i9 & 8388615;
        if (i10 != 16) {
            paddingTop = i10 != 80 ? getPaddingTop() : ((getPaddingTop() + i4) - i2) - this.mTotalLength;
        } else {
            paddingTop = (((i4 - i2) - this.mTotalLength) / 2) + getPaddingTop();
        }
        int childrenSkipCount = 0;
        while (childrenSkipCount < virtualChildCount) {
            View virtualChildAt = this.getVirtualChildAt(childrenSkipCount);
            if (virtualChildAt == null) {
                paddingTop = this.measureNullChild(childrenSkipCount) + paddingTop;
            } else {
                if (virtualChildAt.getVisibility() != 8) {
                    int measuredWidth = virtualChildAt.getMeasuredWidth();
                    int measuredHeight = virtualChildAt.getMeasuredHeight();
                    LayoutParams layoutParams = (LayoutParams) virtualChildAt.getLayoutParams();
                    int i12 = ((LinearLayout.LayoutParams) layoutParams).gravity;
                    if (i12 < 0) {
                        i12 = i11;
                    }
                    int absoluteGravity = Gravity.getAbsoluteGravity(i12, this.getLayoutDirection()) & 7;
                    if (absoluteGravity != 1) {
                        if (absoluteGravity != 5) {
                            i7 = ((LinearLayout.LayoutParams) layoutParams).leftMargin + paddingLeft;
                        } else {
                            i5 = paddingRight - measuredWidth;
                            i6 = ((LinearLayout.LayoutParams) layoutParams).rightMargin;
                        }
                        int i13 = i7;
                        if (this.hasDividerBeforeChildAt(childrenSkipCount)) {
                            paddingTop += this.mDividerHeight;
                        }
                        int i14 = paddingTop + ((LinearLayout.LayoutParams) layoutParams).topMargin;
                        linearLayoutCompat = this;
                        linearLayoutCompat.setChildFrame(virtualChildAt, i13, this.getLocationOffset(virtualChildAt) + i14, measuredWidth, measuredHeight);
                        int nextLocationOffset = linearLayoutCompat.getNextLocationOffset(virtualChildAt) + measuredHeight + ((LinearLayout.LayoutParams) layoutParams).bottomMargin + i14;
                        childrenSkipCount += linearLayoutCompat.getChildrenSkipCount(virtualChildAt, childrenSkipCount);
                        paddingTop = nextLocationOffset;
                    } else {
                        i5 = ((paddingRight2 - measuredWidth) / 2) + paddingLeft + ((LinearLayout.LayoutParams) layoutParams).leftMargin;
                        i6 = ((LinearLayout.LayoutParams) layoutParams).rightMargin;
                    }
                    i7 = i5 - i6;
                    int i15 = i7;
                    if (this.hasDividerBeforeChildAt(childrenSkipCount)) {
                        paddingTop += this.mDividerHeight;
                    }
                    int i16 = paddingTop + ((LinearLayout.LayoutParams) layoutParams).topMargin;
                    linearLayoutCompat = this;
                    linearLayoutCompat.setChildFrame(virtualChildAt, i15, this.getLocationOffset(virtualChildAt) + i16, measuredWidth, measuredHeight);
                    int nextLocationOffset2 = linearLayoutCompat.getNextLocationOffset(virtualChildAt) + measuredHeight + ((LinearLayout.LayoutParams) layoutParams).bottomMargin + i16;
                    childrenSkipCount += linearLayoutCompat.getChildrenSkipCount(virtualChildAt, childrenSkipCount);
                    paddingTop = nextLocationOffset2;
                }
                childrenSkipCount++;
                this = linearLayoutCompat;
            }
            linearLayoutCompat = this;
            childrenSkipCount++;
            this = linearLayoutCompat;
        }
    }

    public void measureChildBeforeLayout(View view, int i, int i2, int i3, int i4, int i5) {
        measureChildWithMargins(view, i2, i3, i4, i5);
    }

    /* JADX WARN: Code duplicated, block: B:202:0x0440  */
    public void measureHorizontal(int i, int i2) {
        int[] iArr;
        int i3;
        int i4;
        int i5;
        int i6;
        int iMax;
        int i7;
        int baseline;
        int i8;
        int i9;
        int childrenSkipCount;
        byte b;
        int i10;
        int i11;
        int i12;
        boolean z;
        boolean z2;
        int baseline2;
        LinearLayoutCompat linearLayoutCompat = this;
        linearLayoutCompat.mTotalLength = 0;
        int virtualChildCount = linearLayoutCompat.getVirtualChildCount();
        int mode = View.MeasureSpec.getMode(i);
        int mode2 = View.MeasureSpec.getMode(i2);
        int[] iArr2 = linearLayoutCompat.mMaxAscent;
        if (iArr2 == null || (iArr = linearLayoutCompat.mMaxDescent) == null) {
            iArr2 = new int[4];
            linearLayoutCompat.mMaxAscent = iArr2;
            iArr = new int[4];
            linearLayoutCompat.mMaxDescent = iArr;
        }
        int[] iArr3 = iArr2;
        int[] iArr4 = iArr;
        iArr3[3] = -1;
        iArr3[2] = -1;
        iArr3[1] = -1;
        iArr3[0] = -1;
        iArr4[3] = -1;
        iArr4[2] = -1;
        iArr4[1] = -1;
        iArr4[0] = -1;
        boolean z3 = linearLayoutCompat.mBaselineAligned;
        boolean z4 = linearLayoutCompat.mUseLargestChild;
        int i13 = BasicMeasure.EXACTLY;
        boolean z5 = mode == 1073741824;
        boolean z6 = z4;
        int childrenSkipCount2 = 0;
        int i14 = 0;
        int iMax2 = 0;
        boolean z7 = false;
        int iCombineMeasuredStates = 0;
        boolean z8 = false;
        boolean z9 = true;
        float f = 0.0f;
        int iMax3 = 0;
        int iMax4 = 0;
        while (true) {
            i3 = i14;
            if (childrenSkipCount2 >= virtualChildCount) {
                break;
            }
            boolean z10 = z3;
            View virtualChildAt = linearLayoutCompat.getVirtualChildAt(childrenSkipCount2);
            if (virtualChildAt == null) {
                linearLayoutCompat.mTotalLength = linearLayoutCompat.measureNullChild(childrenSkipCount2) + linearLayoutCompat.mTotalLength;
            } else {
                if (virtualChildAt.getVisibility() == 8) {
                    childrenSkipCount2 += linearLayoutCompat.getChildrenSkipCount(virtualChildAt, childrenSkipCount2);
                } else {
                    if (linearLayoutCompat.hasDividerBeforeChildAt(childrenSkipCount2)) {
                        linearLayoutCompat.mTotalLength += linearLayoutCompat.mDividerWidth;
                    }
                    LayoutParams layoutParams = (LayoutParams) virtualChildAt.getLayoutParams();
                    float f2 = ((LinearLayout.LayoutParams) layoutParams).weight;
                    float f3 = f + f2;
                    if (mode == i13 && ((LinearLayout.LayoutParams) layoutParams).width == 0 && f2 > qf.HUE_RED) {
                        int i15 = linearLayoutCompat.mTotalLength;
                        if (z5) {
                            linearLayoutCompat.mTotalLength = ((LinearLayout.LayoutParams) layoutParams).leftMargin + ((LinearLayout.LayoutParams) layoutParams).rightMargin + i15;
                        } else {
                            linearLayoutCompat.mTotalLength = Math.max(i15, ((LinearLayout.LayoutParams) layoutParams).leftMargin + i15 + ((LinearLayout.LayoutParams) layoutParams).rightMargin);
                        }
                        if (z10) {
                            int iMakeMeasureSpec = View.MeasureSpec.makeMeasureSpec(0, 0);
                            virtualChildAt.measure(iMakeMeasureSpec, iMakeMeasureSpec);
                        } else {
                            z7 = true;
                        }
                        i11 = i3;
                        i12 = BasicMeasure.EXACTLY;
                        z = z6;
                    } else {
                        if (((LinearLayout.LayoutParams) layoutParams).width != 0 || f2 <= qf.HUE_RED) {
                            b = -2;
                            i10 = Integer.MIN_VALUE;
                        } else {
                            b = -2;
                            ((LinearLayout.LayoutParams) layoutParams).width = -2;
                            i10 = 0;
                        }
                        int i16 = f3 == qf.HUE_RED ? linearLayoutCompat.mTotalLength : 0;
                        virtualChildCount = virtualChildCount;
                        mode = mode;
                        iArr3 = iArr3;
                        i11 = i3;
                        i12 = BasicMeasure.EXACTLY;
                        z = z6;
                        iArr4 = iArr4;
                        int i17 = i10;
                        linearLayoutCompat.measureChildBeforeLayout(virtualChildAt, childrenSkipCount2, i, i16, i2, 0);
                        virtualChildAt = virtualChildAt;
                        if (i17 != Integer.MIN_VALUE) {
                            ((LinearLayout.LayoutParams) layoutParams).width = i17;
                        }
                        int measuredWidth = virtualChildAt.getMeasuredWidth();
                        int i18 = linearLayoutCompat.mTotalLength;
                        if (z5) {
                            linearLayoutCompat.mTotalLength = linearLayoutCompat.getNextLocationOffset(virtualChildAt) + ((LinearLayout.LayoutParams) layoutParams).leftMargin + measuredWidth + ((LinearLayout.LayoutParams) layoutParams).rightMargin + i18;
                        } else {
                            linearLayoutCompat.mTotalLength = Math.max(i18, linearLayoutCompat.getNextLocationOffset(virtualChildAt) + i18 + measuredWidth + ((LinearLayout.LayoutParams) layoutParams).leftMargin + ((LinearLayout.LayoutParams) layoutParams).rightMargin);
                        }
                        if (z) {
                            iMax2 = Math.max(measuredWidth, iMax2);
                        }
                    }
                    if (mode2 == i12 || ((LinearLayout.LayoutParams) layoutParams).height != -1) {
                        z2 = false;
                    } else {
                        z2 = true;
                        z8 = true;
                    }
                    int i19 = ((LinearLayout.LayoutParams) layoutParams).topMargin + ((LinearLayout.LayoutParams) layoutParams).bottomMargin;
                    int measuredHeight = virtualChildAt.getMeasuredHeight() + i19;
                    iCombineMeasuredStates = View.combineMeasuredStates(iCombineMeasuredStates, virtualChildAt.getMeasuredState());
                    if (z10 && (baseline2 = virtualChildAt.getBaseline()) != -1) {
                        int i20 = ((LinearLayout.LayoutParams) layoutParams).gravity;
                        if (i20 < 0) {
                            i20 = linearLayoutCompat.mGravity;
                        }
                        int i21 = (((i20 & 112) >> 4) & (-2)) >> 1;
                        iArr3[i21] = Math.max(iArr3[i21], baseline2);
                        iArr4[i21] = Math.max(iArr4[i21], measuredHeight - baseline2);
                    }
                    int iMax5 = Math.max(i11, measuredHeight);
                    z9 = z9 && ((LinearLayout.LayoutParams) layoutParams).height == -1;
                    if (((LinearLayout.LayoutParams) layoutParams).weight > qf.HUE_RED) {
                        if (!z2) {
                            i19 = measuredHeight;
                        }
                        iMax4 = Math.max(iMax4, i19);
                    } else {
                        if (!z2) {
                            i19 = measuredHeight;
                        }
                        iMax3 = Math.max(iMax3, i19);
                    }
                    childrenSkipCount2 += linearLayoutCompat.getChildrenSkipCount(virtualChildAt, childrenSkipCount2);
                    i14 = iMax5;
                    f = f3;
                }
                childrenSkipCount2++;
                z6 = z;
                iArr4 = iArr4;
                z3 = z10;
                mode = mode;
                iArr3 = iArr3;
                virtualChildCount = virtualChildCount;
                i13 = BasicMeasure.EXACTLY;
            }
            virtualChildCount = virtualChildCount;
            mode = mode;
            iArr3 = iArr3;
            iArr4 = iArr4;
            i14 = i3;
            z = z6;
            childrenSkipCount2++;
            z6 = z;
            iArr4 = iArr4;
            z3 = z10;
            mode = mode;
            iArr3 = iArr3;
            virtualChildCount = virtualChildCount;
            i13 = BasicMeasure.EXACTLY;
        }
        boolean z11 = z3;
        int i22 = virtualChildCount;
        int i23 = mode;
        int[] iArr5 = iArr3;
        int[] iArr6 = iArr4;
        int iCombineMeasuredStates2 = iCombineMeasuredStates;
        boolean z12 = z6;
        if (linearLayoutCompat.mTotalLength > 0 && linearLayoutCompat.hasDividerBeforeChildAt(i22)) {
            linearLayoutCompat.mTotalLength += linearLayoutCompat.mDividerWidth;
        }
        int i24 = iArr5[1];
        int iMax6 = (i24 == -1 && iArr5[0] == -1 && iArr5[2] == -1 && iArr5[3] == -1) ? i3 : Math.max(i3, Math.max(iArr6[3], Math.max(iArr6[0], Math.max(iArr6[1], iArr6[2]))) + Math.max(iArr5[3], Math.max(iArr5[0], Math.max(i24, iArr5[2]))));
        int i25 = i23;
        if (z12 && (i25 == Integer.MIN_VALUE || i25 == 0)) {
            linearLayoutCompat.mTotalLength = 0;
            int i26 = 0;
            while (i26 < i22) {
                View virtualChildAt2 = linearLayoutCompat.getVirtualChildAt(i26);
                if (virtualChildAt2 == null) {
                    linearLayoutCompat.mTotalLength = linearLayoutCompat.measureNullChild(i26) + linearLayoutCompat.mTotalLength;
                } else {
                    if (virtualChildAt2.getVisibility() == 8) {
                        childrenSkipCount = i26 + linearLayoutCompat.getChildrenSkipCount(virtualChildAt2, i26);
                    } else {
                        LayoutParams layoutParams2 = (LayoutParams) virtualChildAt2.getLayoutParams();
                        int i27 = linearLayoutCompat.mTotalLength;
                        if (z5) {
                            linearLayoutCompat.mTotalLength = linearLayoutCompat.getNextLocationOffset(virtualChildAt2) + ((LinearLayout.LayoutParams) layoutParams2).leftMargin + iMax2 + ((LinearLayout.LayoutParams) layoutParams2).rightMargin + i27;
                        } else {
                            linearLayoutCompat.mTotalLength = Math.max(i27, linearLayoutCompat.getNextLocationOffset(virtualChildAt2) + i27 + iMax2 + ((LinearLayout.LayoutParams) layoutParams2).leftMargin + ((LinearLayout.LayoutParams) layoutParams2).rightMargin);
                        }
                        childrenSkipCount = i26;
                    }
                    i26 = childrenSkipCount + 1;
                }
                childrenSkipCount = i26;
                i26 = childrenSkipCount + 1;
            }
        }
        int paddingRight = linearLayoutCompat.getPaddingRight() + linearLayoutCompat.getPaddingLeft() + linearLayoutCompat.mTotalLength;
        linearLayoutCompat.mTotalLength = paddingRight;
        int iResolveSizeAndState = View.resolveSizeAndState(Math.max(paddingRight, linearLayoutCompat.getSuggestedMinimumWidth()), i, 0);
        int i28 = (16777215 & iResolveSizeAndState) - linearLayoutCompat.mTotalLength;
        if (z7 || (i28 != 0 && f > qf.HUE_RED)) {
            float f4 = linearLayoutCompat.mWeightSum;
            if (f4 > qf.HUE_RED) {
                f = f4;
            }
            iArr5[3] = -1;
            iArr5[2] = -1;
            iArr5[1] = -1;
            iArr5[0] = -1;
            iArr6[3] = -1;
            iArr6[2] = -1;
            iArr6[1] = -1;
            iArr6[0] = -1;
            linearLayoutCompat.mTotalLength = 0;
            iMax6 = -1;
            int i29 = 0;
            while (i29 < i22) {
                View virtualChildAt3 = linearLayoutCompat.getVirtualChildAt(i29);
                if (virtualChildAt3 == null || virtualChildAt3.getVisibility() == 8) {
                    i25 = i25;
                    iResolveSizeAndState = iResolveSizeAndState;
                } else {
                    LayoutParams layoutParams3 = (LayoutParams) virtualChildAt3.getLayoutParams();
                    float f5 = ((LinearLayout.LayoutParams) layoutParams3).weight;
                    if (f5 > qf.HUE_RED) {
                        int i30 = (int) ((i28 * f5) / f);
                        f -= f5;
                        i28 -= i30;
                        int childMeasureSpec = ViewGroup.getChildMeasureSpec(i2, linearLayoutCompat.getPaddingBottom() + linearLayoutCompat.getPaddingTop() + ((LinearLayout.LayoutParams) layoutParams3).topMargin + ((LinearLayout.LayoutParams) layoutParams3).bottomMargin, ((LinearLayout.LayoutParams) layoutParams3).height);
                        if (((LinearLayout.LayoutParams) layoutParams3).width == 0) {
                            i9 = BasicMeasure.EXACTLY;
                            if (i25 == 1073741824) {
                                virtualChildAt3.measure(View.MeasureSpec.makeMeasureSpec(i30 > 0 ? i30 : 0, BasicMeasure.EXACTLY), childMeasureSpec);
                            }
                            iCombineMeasuredStates2 = View.combineMeasuredStates(iCombineMeasuredStates2, virtualChildAt3.getMeasuredState() & (-16777216));
                        } else {
                            i9 = BasicMeasure.EXACTLY;
                        }
                        int measuredWidth2 = virtualChildAt3.getMeasuredWidth() + i30;
                        if (measuredWidth2 < 0) {
                            measuredWidth2 = 0;
                        }
                        virtualChildAt3.measure(View.MeasureSpec.makeMeasureSpec(measuredWidth2, i9), childMeasureSpec);
                        iCombineMeasuredStates2 = View.combineMeasuredStates(iCombineMeasuredStates2, virtualChildAt3.getMeasuredState() & (-16777216));
                    } else {
                        i25 = i25;
                    }
                    int i31 = linearLayoutCompat.mTotalLength;
                    if (z5) {
                        linearLayoutCompat.mTotalLength = linearLayoutCompat.getNextLocationOffset(virtualChildAt3) + virtualChildAt3.getMeasuredWidth() + ((LinearLayout.LayoutParams) layoutParams3).leftMargin + ((LinearLayout.LayoutParams) layoutParams3).rightMargin + i31;
                    } else {
                        linearLayoutCompat.mTotalLength = Math.max(i31, linearLayoutCompat.getNextLocationOffset(virtualChildAt3) + virtualChildAt3.getMeasuredWidth() + i31 + ((LinearLayout.LayoutParams) layoutParams3).leftMargin + ((LinearLayout.LayoutParams) layoutParams3).rightMargin);
                    }
                    boolean z13 = mode2 != 1073741824 && ((LinearLayout.LayoutParams) layoutParams3).height == -1;
                    int i32 = ((LinearLayout.LayoutParams) layoutParams3).topMargin + ((LinearLayout.LayoutParams) layoutParams3).bottomMargin;
                    int measuredHeight2 = virtualChildAt3.getMeasuredHeight() + i32;
                    iMax6 = Math.max(iMax6, measuredHeight2);
                    if (!z13) {
                        i32 = measuredHeight2;
                    }
                    int iMax7 = Math.max(iMax3, i32);
                    if (z9) {
                        i7 = -1;
                        boolean z14 = ((LinearLayout.LayoutParams) layoutParams3).height == -1;
                        if (z11 && (baseline = virtualChildAt3.getBaseline()) != i7) {
                            i8 = ((LinearLayout.LayoutParams) layoutParams3).gravity;
                            if (i8 < 0) {
                                i8 = linearLayoutCompat.mGravity;
                            }
                            int i33 = (((i8 & 112) >> 4) & (-2)) >> 1;
                            iArr5[i33] = Math.max(iArr5[i33], baseline);
                            iArr6[i33] = Math.max(iArr6[i33], measuredHeight2 - baseline);
                        }
                        iMax3 = iMax7;
                        z9 = z14;
                    } else {
                        i7 = -1;
                    }
                    if (z11) {
                        i8 = ((LinearLayout.LayoutParams) layoutParams3).gravity;
                        if (i8 < 0) {
                            i8 = linearLayoutCompat.mGravity;
                        }
                        int i34 = (((i8 & 112) >> 4) & (-2)) >> 1;
                        iArr5[i34] = Math.max(iArr5[i34], baseline);
                        iArr6[i34] = Math.max(iArr6[i34], measuredHeight2 - baseline);
                    }
                    iMax3 = iMax7;
                    z9 = z14;
                }
                i29++;
                iResolveSizeAndState = iResolveSizeAndState;
                i25 = i25;
            }
            i4 = iResolveSizeAndState;
            i5 = -16777216;
            linearLayoutCompat.mTotalLength = linearLayoutCompat.getPaddingRight() + linearLayoutCompat.getPaddingLeft() + linearLayoutCompat.mTotalLength;
            int i35 = iArr5[1];
            if (i35 == -1 && iArr5[0] == -1 && iArr5[2] == -1 && iArr5[3] == -1) {
                i6 = 0;
            } else {
                i6 = 0;
                iMax6 = Math.max(iMax6, Math.max(iArr6[3], Math.max(iArr6[0], Math.max(iArr6[1], iArr6[2]))) + Math.max(iArr5[3], Math.max(iArr5[0], Math.max(i35, iArr5[2]))));
            }
            iMax = iMax3;
        } else {
            iMax = Math.max(iMax3, iMax4);
            if (z12 && i25 != 1073741824) {
                for (int i36 = 0; i36 < i22; i36++) {
                    View virtualChildAt4 = linearLayoutCompat.getVirtualChildAt(i36);
                    if (virtualChildAt4 != null && virtualChildAt4.getVisibility() != 8 && ((LinearLayout.LayoutParams) ((LayoutParams) virtualChildAt4.getLayoutParams())).weight > qf.HUE_RED) {
                        virtualChildAt4.measure(View.MeasureSpec.makeMeasureSpec(iMax2, BasicMeasure.EXACTLY), View.MeasureSpec.makeMeasureSpec(virtualChildAt4.getMeasuredHeight(), BasicMeasure.EXACTLY));
                    }
                }
            }
            i4 = iResolveSizeAndState;
            i5 = -16777216;
            i6 = 0;
        }
        if (z9 || mode2 == 1073741824) {
            iMax = iMax6;
        }
        linearLayoutCompat.setMeasuredDimension(i4 | (iCombineMeasuredStates2 & i5), View.resolveSizeAndState(Math.max(linearLayoutCompat.getPaddingBottom() + linearLayoutCompat.getPaddingTop() + iMax, linearLayoutCompat.getSuggestedMinimumHeight()), i2, iCombineMeasuredStates2 << 16));
        if (z8) {
            int iMakeMeasureSpec2 = View.MeasureSpec.makeMeasureSpec(linearLayoutCompat.getMeasuredHeight(), BasicMeasure.EXACTLY);
            int i37 = i6;
            while (i37 < i22) {
                int i38 = iMakeMeasureSpec2;
                View virtualChildAt5 = linearLayoutCompat.getVirtualChildAt(i37);
                if (virtualChildAt5.getVisibility() != 8) {
                    LayoutParams layoutParams4 = (LayoutParams) virtualChildAt5.getLayoutParams();
                    if (((LinearLayout.LayoutParams) layoutParams4).height == -1) {
                        int i39 = ((LinearLayout.LayoutParams) layoutParams4).width;
                        ((LinearLayout.LayoutParams) layoutParams4).width = virtualChildAt5.getMeasuredWidth();
                        linearLayoutCompat.measureChildWithMargins(virtualChildAt5, i, 0, i38, 0);
                        ((LinearLayout.LayoutParams) layoutParams4).width = i39;
                    }
                }
                i37++;
                linearLayoutCompat = this;
                iMakeMeasureSpec2 = i38;
            }
        }
    }

    public int measureNullChild(int i) {
        return 0;
    }

    /* JADX WARN: Code duplicated, block: B:150:0x02f5  */
    public void measureVertical(int i, int i2) {
        int iMax;
        int i3;
        int i4;
        boolean z;
        int i5;
        int i6;
        int i7;
        int i8;
        boolean z2;
        int i9;
        int i10;
        int i11;
        int i12;
        int i13;
        int i14;
        View view;
        boolean z3;
        int iMax2;
        LinearLayoutCompat linearLayoutCompat = this;
        linearLayoutCompat.mTotalLength = 0;
        int virtualChildCount = linearLayoutCompat.getVirtualChildCount();
        int mode = View.MeasureSpec.getMode(i);
        int mode2 = View.MeasureSpec.getMode(i2);
        int i15 = linearLayoutCompat.mBaselineAlignedChildIndex;
        boolean z4 = linearLayoutCompat.mUseLargestChild;
        int childrenSkipCount = 0;
        int i16 = 0;
        int iMax3 = 0;
        int i17 = 0;
        int i18 = 0;
        int iMax4 = 0;
        boolean z5 = false;
        boolean z6 = false;
        float f = qf.HUE_RED;
        boolean z7 = true;
        while (true) {
            int i19 = i16;
            int i20 = 8;
            if (childrenSkipCount >= virtualChildCount) {
                float f2 = f;
                int i21 = virtualChildCount;
                boolean z8 = z4;
                int i22 = iMax4;
                int iMax5 = i17;
                int iCombineMeasuredStates = i18;
                int i23 = mode2;
                int i24 = iMax3;
                if (linearLayoutCompat.mTotalLength > 0 && linearLayoutCompat.hasDividerBeforeChildAt(i21)) {
                    linearLayoutCompat.mTotalLength += linearLayoutCompat.mDividerHeight;
                }
                int i25 = i23;
                if (z8 && (i25 == Integer.MIN_VALUE || i25 == 0)) {
                    linearLayoutCompat.mTotalLength = 0;
                    int childrenSkipCount2 = 0;
                    while (childrenSkipCount2 < i21) {
                        View virtualChildAt = linearLayoutCompat.getVirtualChildAt(childrenSkipCount2);
                        if (virtualChildAt == null) {
                            linearLayoutCompat.mTotalLength = linearLayoutCompat.measureNullChild(childrenSkipCount2) + linearLayoutCompat.mTotalLength;
                        } else if (virtualChildAt.getVisibility() == i20) {
                            childrenSkipCount2 += linearLayoutCompat.getChildrenSkipCount(virtualChildAt, childrenSkipCount2);
                        } else {
                            LayoutParams layoutParams = (LayoutParams) virtualChildAt.getLayoutParams();
                            int i26 = linearLayoutCompat.mTotalLength;
                            linearLayoutCompat.mTotalLength = Math.max(i26, linearLayoutCompat.getNextLocationOffset(virtualChildAt) + i26 + i24 + ((LinearLayout.LayoutParams) layoutParams).topMargin + ((LinearLayout.LayoutParams) layoutParams).bottomMargin);
                        }
                        childrenSkipCount2++;
                        i20 = 8;
                    }
                }
                int paddingBottom = linearLayoutCompat.getPaddingBottom() + linearLayoutCompat.getPaddingTop() + linearLayoutCompat.mTotalLength;
                linearLayoutCompat.mTotalLength = paddingBottom;
                int iResolveSizeAndState = View.resolveSizeAndState(Math.max(paddingBottom, linearLayoutCompat.getSuggestedMinimumHeight()), i2, 0);
                int i27 = (16777215 & iResolveSizeAndState) - linearLayoutCompat.mTotalLength;
                if (z5 || (i27 != 0 && f2 > qf.HUE_RED)) {
                    float f3 = linearLayoutCompat.mWeightSum;
                    if (f3 > qf.HUE_RED) {
                        f2 = f3;
                    }
                    linearLayoutCompat.mTotalLength = 0;
                    int i28 = i22;
                    int i29 = i27;
                    int i30 = 0;
                    while (i30 < i21) {
                        View virtualChildAt2 = linearLayoutCompat.getVirtualChildAt(i30);
                        if (virtualChildAt2.getVisibility() == 8) {
                            i3 = i25;
                        } else {
                            LayoutParams layoutParams2 = (LayoutParams) virtualChildAt2.getLayoutParams();
                            float f4 = ((LinearLayout.LayoutParams) layoutParams2).weight;
                            if (f4 > qf.HUE_RED) {
                                int i31 = (int) ((i29 * f4) / f2);
                                f2 -= f4;
                                i29 -= i31;
                                int childMeasureSpec = ViewGroup.getChildMeasureSpec(i, linearLayoutCompat.getPaddingRight() + linearLayoutCompat.getPaddingLeft() + ((LinearLayout.LayoutParams) layoutParams2).leftMargin + ((LinearLayout.LayoutParams) layoutParams2).rightMargin, ((LinearLayout.LayoutParams) layoutParams2).width);
                                if (((LinearLayout.LayoutParams) layoutParams2).height == 0) {
                                    i5 = BasicMeasure.EXACTLY;
                                    if (i25 == 1073741824) {
                                        if (i31 <= 0) {
                                            i31 = 0;
                                        }
                                        virtualChildAt2.measure(childMeasureSpec, View.MeasureSpec.makeMeasureSpec(i31, BasicMeasure.EXACTLY));
                                    }
                                    iCombineMeasuredStates = View.combineMeasuredStates(iCombineMeasuredStates, virtualChildAt2.getMeasuredState() & WorkInfo.STOP_REASON_NOT_STOPPED);
                                } else {
                                    i5 = BasicMeasure.EXACTLY;
                                }
                                int measuredHeight = virtualChildAt2.getMeasuredHeight() + i31;
                                if (measuredHeight < 0) {
                                    measuredHeight = 0;
                                }
                                virtualChildAt2.measure(childMeasureSpec, View.MeasureSpec.makeMeasureSpec(measuredHeight, i5));
                                iCombineMeasuredStates = View.combineMeasuredStates(iCombineMeasuredStates, virtualChildAt2.getMeasuredState() & WorkInfo.STOP_REASON_NOT_STOPPED);
                            }
                            int i32 = ((LinearLayout.LayoutParams) layoutParams2).leftMargin + ((LinearLayout.LayoutParams) layoutParams2).rightMargin;
                            int measuredWidth = virtualChildAt2.getMeasuredWidth() + i32;
                            iMax5 = Math.max(iMax5, measuredWidth);
                            if (mode != 1073741824) {
                                i3 = i25;
                                i4 = -1;
                                if (((LinearLayout.LayoutParams) layoutParams2).width != -1) {
                                }
                                int iMax6 = Math.max(i28, i32);
                                if (z7 || ((LinearLayout.LayoutParams) layoutParams2).width != i4) {
                                    z = false;
                                } else {
                                    z = true;
                                }
                                int i33 = linearLayoutCompat.mTotalLength;
                                linearLayoutCompat.mTotalLength = Math.max(i33, linearLayoutCompat.getNextLocationOffset(virtualChildAt2) + virtualChildAt2.getMeasuredHeight() + i33 + ((LinearLayout.LayoutParams) layoutParams2).topMargin + ((LinearLayout.LayoutParams) layoutParams2).bottomMargin);
                                z7 = z;
                                i28 = iMax6;
                            } else {
                                i3 = i25;
                                i4 = -1;
                            }
                            i32 = measuredWidth;
                            int iMax7 = Math.max(i28, i32);
                            if (z7) {
                                z = false;
                            } else {
                                z = false;
                            }
                            int i34 = linearLayoutCompat.mTotalLength;
                            linearLayoutCompat.mTotalLength = Math.max(i34, linearLayoutCompat.getNextLocationOffset(virtualChildAt2) + virtualChildAt2.getMeasuredHeight() + i34 + ((LinearLayout.LayoutParams) layoutParams2).topMargin + ((LinearLayout.LayoutParams) layoutParams2).bottomMargin);
                            z7 = z;
                            i28 = iMax7;
                        }
                        i30++;
                        i25 = i3;
                    }
                    linearLayoutCompat.mTotalLength = linearLayoutCompat.getPaddingBottom() + linearLayoutCompat.getPaddingTop() + linearLayoutCompat.mTotalLength;
                    iMax = i28;
                } else {
                    iMax = Math.max(i22, i19);
                    if (z8 && i25 != 1073741824) {
                        for (int i35 = 0; i35 < i21; i35++) {
                            View virtualChildAt3 = linearLayoutCompat.getVirtualChildAt(i35);
                            if (virtualChildAt3 != null && virtualChildAt3.getVisibility() != 8 && ((LinearLayout.LayoutParams) ((LayoutParams) virtualChildAt3.getLayoutParams())).weight > qf.HUE_RED) {
                                virtualChildAt3.measure(View.MeasureSpec.makeMeasureSpec(virtualChildAt3.getMeasuredWidth(), BasicMeasure.EXACTLY), View.MeasureSpec.makeMeasureSpec(i24, BasicMeasure.EXACTLY));
                            }
                        }
                    }
                }
                if (z7 || mode == 1073741824) {
                    iMax = iMax5;
                }
                linearLayoutCompat.setMeasuredDimension(View.resolveSizeAndState(Math.max(linearLayoutCompat.getPaddingRight() + linearLayoutCompat.getPaddingLeft() + iMax, linearLayoutCompat.getSuggestedMinimumWidth()), i, iCombineMeasuredStates), iResolveSizeAndState);
                if (z6) {
                    int iMakeMeasureSpec = View.MeasureSpec.makeMeasureSpec(linearLayoutCompat.getMeasuredWidth(), BasicMeasure.EXACTLY);
                    int i36 = 0;
                    while (i36 < i21) {
                        View virtualChildAt4 = linearLayoutCompat.getVirtualChildAt(i36);
                        if (virtualChildAt4.getVisibility() != 8) {
                            LayoutParams layoutParams3 = (LayoutParams) virtualChildAt4.getLayoutParams();
                            if (((LinearLayout.LayoutParams) layoutParams3).width == -1) {
                                int i37 = ((LinearLayout.LayoutParams) layoutParams3).height;
                                ((LinearLayout.LayoutParams) layoutParams3).height = virtualChildAt4.getMeasuredHeight();
                                linearLayoutCompat.measureChildWithMargins(virtualChildAt4, iMakeMeasureSpec, 0, i2, 0);
                                ((LinearLayout.LayoutParams) layoutParams3).height = i37;
                            }
                        }
                        i36++;
                        linearLayoutCompat = this;
                    }
                    return;
                }
                return;
            }
            float f5 = f;
            View virtualChildAt5 = linearLayoutCompat.getVirtualChildAt(childrenSkipCount);
            if (virtualChildAt5 == null) {
                linearLayoutCompat.mTotalLength = linearLayoutCompat.measureNullChild(childrenSkipCount) + linearLayoutCompat.mTotalLength;
            } else {
                if (virtualChildAt5.getVisibility() == 8) {
                    childrenSkipCount += linearLayoutCompat.getChildrenSkipCount(virtualChildAt5, childrenSkipCount);
                } else {
                    if (linearLayoutCompat.hasDividerBeforeChildAt(childrenSkipCount)) {
                        linearLayoutCompat.mTotalLength += linearLayoutCompat.mDividerHeight;
                    }
                    LayoutParams layoutParams4 = (LayoutParams) virtualChildAt5.getLayoutParams();
                    float f6 = ((LinearLayout.LayoutParams) layoutParams4).weight;
                    f5 += f6;
                    if (mode2 == 1073741824 && ((LinearLayout.LayoutParams) layoutParams4).height == 0 && f6 > qf.HUE_RED) {
                        int i38 = linearLayoutCompat.mTotalLength;
                        linearLayoutCompat.mTotalLength = Math.max(i38, ((LinearLayout.LayoutParams) layoutParams4).topMargin + i38 + ((LinearLayout.LayoutParams) layoutParams4).bottomMargin);
                        view = virtualChildAt5;
                        i13 = virtualChildCount;
                        z2 = z4;
                        i9 = iMax4;
                        z5 = true;
                        i10 = i19;
                        i14 = i17;
                        i11 = i18;
                        i12 = mode2;
                    } else {
                        if (((LinearLayout.LayoutParams) layoutParams4).height != 0 || f6 <= qf.HUE_RED) {
                            i6 = Integer.MIN_VALUE;
                        } else {
                            ((LinearLayout.LayoutParams) layoutParams4).height = -2;
                            i6 = 0;
                        }
                        if (f5 == qf.HUE_RED) {
                            int i39 = i18;
                            i8 = linearLayoutCompat.mTotalLength;
                            i7 = i39;
                        } else {
                            i7 = i18;
                            i8 = 0;
                        }
                        int i40 = iMax3;
                        z2 = z4;
                        i9 = iMax4;
                        i10 = i19;
                        i11 = i7;
                        i12 = mode2;
                        i13 = virtualChildCount;
                        i14 = i17;
                        linearLayoutCompat.measureChildBeforeLayout(virtualChildAt5, childrenSkipCount, i, 0, i2, i8);
                        view = virtualChildAt5;
                        if (i6 != Integer.MIN_VALUE) {
                            ((LinearLayout.LayoutParams) layoutParams4).height = i6;
                        }
                        int measuredHeight2 = view.getMeasuredHeight();
                        int i41 = linearLayoutCompat.mTotalLength;
                        linearLayoutCompat.mTotalLength = Math.max(i41, linearLayoutCompat.getNextLocationOffset(view) + i41 + measuredHeight2 + ((LinearLayout.LayoutParams) layoutParams4).topMargin + ((LinearLayout.LayoutParams) layoutParams4).bottomMargin);
                        iMax3 = z2 ? Math.max(measuredHeight2, i40) : i40;
                    }
                    if (i15 >= 0 && i15 == childrenSkipCount + 1) {
                        linearLayoutCompat.mBaselineChildTop = linearLayoutCompat.mTotalLength;
                    }
                    if (childrenSkipCount < i15 && ((LinearLayout.LayoutParams) layoutParams4).weight > qf.HUE_RED) {
                        t31.b("A child of LinearLayout with index less than mBaselineAlignedChildIndex has weight > 0, which won't work.  Either remove the weight, or don't set mBaselineAlignedChildIndex.");
                        return;
                    }
                    if (mode == 1073741824 || ((LinearLayout.LayoutParams) layoutParams4).width != -1) {
                        z3 = false;
                    } else {
                        z3 = true;
                        z6 = true;
                    }
                    int i42 = ((LinearLayout.LayoutParams) layoutParams4).leftMargin + ((LinearLayout.LayoutParams) layoutParams4).rightMargin;
                    int measuredWidth2 = view.getMeasuredWidth() + i42;
                    int iMax8 = Math.max(i14, measuredWidth2);
                    int iCombineMeasuredStates2 = View.combineMeasuredStates(i11, view.getMeasuredState());
                    z7 = z7 && ((LinearLayout.LayoutParams) layoutParams4).width == -1;
                    if (((LinearLayout.LayoutParams) layoutParams4).weight > qf.HUE_RED) {
                        if (!z3) {
                            i42 = measuredWidth2;
                        }
                        iMax2 = Math.max(i10, i42);
                        iMax4 = i9;
                    } else {
                        if (!z3) {
                            i42 = measuredWidth2;
                        }
                        iMax4 = Math.max(i9, i42);
                        iMax2 = i10;
                    }
                    childrenSkipCount += linearLayoutCompat.getChildrenSkipCount(view, childrenSkipCount);
                    i16 = iMax2;
                    i17 = iMax8;
                    i18 = iCombineMeasuredStates2;
                }
                childrenSkipCount++;
                mode2 = i12;
                f = f5;
                virtualChildCount = i13;
                z4 = z2;
            }
            i13 = virtualChildCount;
            z2 = z4;
            i16 = i19;
            i12 = mode2;
            childrenSkipCount++;
            mode2 = i12;
            f = f5;
            virtualChildCount = i13;
            z4 = z2;
        }
    }

    @Override // android.view.View
    public void onDraw(Canvas canvas) {
        if (this.mDivider == null) {
            return;
        }
        if (this.mOrientation == 1) {
            drawDividersVertical(canvas);
        } else {
            drawDividersHorizontal(canvas);
        }
    }

    @Override // android.view.View
    public void onInitializeAccessibilityEvent(AccessibilityEvent accessibilityEvent) {
        super.onInitializeAccessibilityEvent(accessibilityEvent);
        accessibilityEvent.setClassName(ACCESSIBILITY_CLASS_NAME);
    }

    @Override // android.view.View
    public void onInitializeAccessibilityNodeInfo(AccessibilityNodeInfo accessibilityNodeInfo) {
        super.onInitializeAccessibilityNodeInfo(accessibilityNodeInfo);
        accessibilityNodeInfo.setClassName(ACCESSIBILITY_CLASS_NAME);
    }

    @Override // android.view.ViewGroup, android.view.View
    public void onLayout(boolean z, int i, int i2, int i3, int i4) {
        if (this.mOrientation == 1) {
            layoutVertical(i, i2, i3, i4);
        } else {
            layoutHorizontal(i, i2, i3, i4);
        }
    }

    @Override // android.view.View
    public void onMeasure(int i, int i2) {
        if (this.mOrientation == 1) {
            measureVertical(i, i2);
        } else {
            measureHorizontal(i, i2);
        }
    }

    public void setBaselineAligned(boolean z) {
        this.mBaselineAligned = z;
    }

    public void setBaselineAlignedChildIndex(int i) {
        if (i >= 0 && i < getChildCount()) {
            this.mBaselineAlignedChildIndex = i;
            return;
        }
        throw new IllegalArgumentException("base aligned child index out of range (0, " + getChildCount() + ")");
    }

    public void setDividerDrawable(Drawable drawable) {
        if (drawable == this.mDivider) {
            return;
        }
        this.mDivider = drawable;
        if (drawable != null) {
            this.mDividerWidth = drawable.getIntrinsicWidth();
            this.mDividerHeight = drawable.getIntrinsicHeight();
        } else {
            this.mDividerWidth = 0;
            this.mDividerHeight = 0;
        }
        setWillNotDraw(drawable == null);
        requestLayout();
    }

    public void setDividerPadding(int i) {
        this.mDividerPadding = i;
    }

    public void setGravity(int i) {
        if (this.mGravity != i) {
            if ((8388615 & i) == 0) {
                i |= 8388611;
            }
            if ((i & 112) == 0) {
                i |= 48;
            }
            this.mGravity = i;
            requestLayout();
        }
    }

    public void setHorizontalGravity(int i) {
        int i2 = i & 8388615;
        int i3 = this.mGravity;
        if ((8388615 & i3) != i2) {
            this.mGravity = i2 | ((-8388616) & i3);
            requestLayout();
        }
    }

    public void setMeasureWithLargestChildEnabled(boolean z) {
        this.mUseLargestChild = z;
    }

    public void setOrientation(int i) {
        if (this.mOrientation != i) {
            this.mOrientation = i;
            requestLayout();
        }
    }

    public void setShowDividers(int i) {
        if (i != this.mShowDividers) {
            requestLayout();
        }
        this.mShowDividers = i;
    }

    public void setVerticalGravity(int i) {
        int i2 = i & 112;
        int i3 = this.mGravity;
        if ((i3 & 112) != i2) {
            this.mGravity = i2 | (i3 & (-113));
            requestLayout();
        }
    }

    public void setWeightSum(float f) {
        this.mWeightSum = Math.max(qf.HUE_RED, f);
    }

    @Override // android.view.ViewGroup
    public boolean shouldDelayChildPressedState() {
        return false;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class LayoutParams extends LinearLayout.LayoutParams {
        public LayoutParams(Context context, AttributeSet attributeSet) {
            super(context, attributeSet);
        }

        public LayoutParams(int i, int i2) {
            super(i, i2);
        }

        public LayoutParams(int i, int i2, float f) {
            super(i, i2, f);
        }

        public LayoutParams(ViewGroup.LayoutParams layoutParams) {
            super(layoutParams);
        }

        public LayoutParams(ViewGroup.MarginLayoutParams marginLayoutParams) {
            super(marginLayoutParams);
        }
    }

    @Override // android.view.ViewGroup
    public LayoutParams generateLayoutParams(AttributeSet attributeSet) {
        return new LayoutParams(getContext(), attributeSet);
    }

    public LinearLayoutCompat(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, 0);
    }

    public LinearLayoutCompat(Context context) {
        this(context, null);
    }
}
