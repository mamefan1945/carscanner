package androidx.constraintlayout.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.graphics.Color;
import android.util.AttributeSet;
import android.util.Log;
import android.util.SparseArray;
import android.util.SparseIntArray;
import android.util.Xml;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import androidx.constraintlayout.core.motion.utils.Easing;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import androidx.constraintlayout.core.widgets.HelperWidget;
import androidx.constraintlayout.motion.widget.Debug;
import androidx.constraintlayout.motion.widget.MotionLayout;
import androidx.constraintlayout.motion.widget.MotionScene;
import androidx.constraintlayout.motion.widget.ViewTransition;
import androidx.exifinterface.media.ExifInterface;
import com.google.android.gms.ads.AdError;
import defpackage.cs;
import defpackage.gi1;
import defpackage.jj1;
import defpackage.kq0;
import defpackage.my1;
import defpackage.qf;
import defpackage.sg1;
import defpackage.t31;
import java.io.IOException;
import java.io.Writer;
import java.lang.reflect.Field;
import java.lang.reflect.Modifier;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.Locale;
import java.util.Set;
import org.xmlpull.v1.XmlPullParser;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ConstraintSet {
    public static final int BASELINE = 5;
    public static final int BOTTOM = 4;
    public static final int CHAIN_PACKED = 2;
    public static final int CHAIN_SPREAD = 0;
    public static final int CHAIN_SPREAD_INSIDE = 1;
    public static final int CIRCLE_REFERENCE = 8;
    public static final int END = 7;
    public static final int GONE = 8;
    public static final int HORIZONTAL = 0;
    public static final int HORIZONTAL_GUIDELINE = 0;
    public static final int INVISIBLE = 4;
    public static final int LEFT = 1;
    public static final int MATCH_CONSTRAINT = 0;
    public static final int MATCH_CONSTRAINT_PERCENT = 2;
    public static final int MATCH_CONSTRAINT_SPREAD = 0;
    public static final int MATCH_CONSTRAINT_WRAP = 1;
    public static final int PARENT_ID = 0;
    public static final int RIGHT = 2;
    public static final int ROTATE_LEFT_OF_PORTRATE = 4;
    public static final int ROTATE_NONE = 0;
    public static final int ROTATE_PORTRATE_OF_LEFT = 2;
    public static final int ROTATE_PORTRATE_OF_RIGHT = 1;
    public static final int ROTATE_RIGHT_OF_PORTRATE = 3;
    public static final int START = 6;
    public static final int TOP = 3;
    public static final int UNSET = -1;
    public static final int VERTICAL = 1;
    public static final int VERTICAL_GUIDELINE = 1;
    public static final int VISIBILITY_MODE_IGNORE = 1;
    public static final int VISIBILITY_MODE_NORMAL = 0;
    public static final int VISIBLE = 0;
    public static final int WRAP_CONTENT = -2;
    public static final int[] f = {0, 4, 8};
    public static final SparseIntArray g;
    public static final SparseIntArray h;
    public boolean a;
    public String mIdString;
    public String derivedState = "";
    public String[] b = new String[0];
    public int mRotate = 0;
    public final HashMap c = new HashMap();
    public boolean d = true;
    public final HashMap e = new HashMap();

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Constraint {
        public int a;
        public String b;
        public Delta c;
        public final PropertySet propertySet = new PropertySet();
        public final Motion motion = new Motion();
        public final Layout layout = new Layout();
        public final Transform transform = new Transform();
        public HashMap<String, ConstraintAttribute> mCustomConstraints = new HashMap<>();

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static class Delta {
            public int[] a = new int[10];
            public int[] b = new int[10];
            public int c = 0;
            public int[] d = new int[10];
            public float[] e = new float[10];
            public int f = 0;
            public int[] g = new int[5];
            public String[] h = new String[5];
            public int i = 0;
            public int[] j = new int[4];
            public boolean[] k = new boolean[4];
            public int l = 0;

            public final void a(int i, float f) {
                int i2 = this.f;
                int[] iArr = this.d;
                if (i2 >= iArr.length) {
                    this.d = Arrays.copyOf(iArr, iArr.length * 2);
                    float[] fArr = this.e;
                    this.e = Arrays.copyOf(fArr, fArr.length * 2);
                }
                int[] iArr2 = this.d;
                int i3 = this.f;
                iArr2[i3] = i;
                float[] fArr2 = this.e;
                this.f = i3 + 1;
                fArr2[i3] = f;
            }

            public final void b(int i, int i2) {
                int i3 = this.c;
                int[] iArr = this.a;
                if (i3 >= iArr.length) {
                    this.a = Arrays.copyOf(iArr, iArr.length * 2);
                    int[] iArr2 = this.b;
                    this.b = Arrays.copyOf(iArr2, iArr2.length * 2);
                }
                int[] iArr3 = this.a;
                int i4 = this.c;
                iArr3[i4] = i;
                int[] iArr4 = this.b;
                this.c = i4 + 1;
                iArr4[i4] = i2;
            }

            public final void c(int i, String str) {
                int i2 = this.i;
                int[] iArr = this.g;
                if (i2 >= iArr.length) {
                    this.g = Arrays.copyOf(iArr, iArr.length * 2);
                    String[] strArr = this.h;
                    this.h = (String[]) Arrays.copyOf(strArr, strArr.length * 2);
                }
                int[] iArr2 = this.g;
                int i3 = this.i;
                iArr2[i3] = i;
                String[] strArr2 = this.h;
                this.i = i3 + 1;
                strArr2[i3] = str;
            }

            public final void d(int i, boolean z) {
                int i2 = this.l;
                int[] iArr = this.j;
                if (i2 >= iArr.length) {
                    this.j = Arrays.copyOf(iArr, iArr.length * 2);
                    boolean[] zArr = this.k;
                    this.k = Arrays.copyOf(zArr, zArr.length * 2);
                }
                int[] iArr2 = this.j;
                int i3 = this.l;
                iArr2[i3] = i;
                boolean[] zArr2 = this.k;
                this.l = i3 + 1;
                zArr2[i3] = z;
            }

            public final void e(Constraint constraint) {
                for (int i = 0; i < this.c; i++) {
                    int i2 = this.a[i];
                    int i3 = this.b[i];
                    int i4 = ConstraintSet.ROTATE_NONE;
                    if (i2 == 6) {
                        constraint.layout.editorAbsoluteX = i3;
                    } else if (i2 == 7) {
                        constraint.layout.editorAbsoluteY = i3;
                    } else if (i2 == 8) {
                        constraint.layout.endMargin = i3;
                    } else if (i2 == 27) {
                        constraint.layout.orientation = i3;
                    } else if (i2 == 28) {
                        constraint.layout.rightMargin = i3;
                    } else if (i2 == 41) {
                        constraint.layout.horizontalChainStyle = i3;
                    } else if (i2 == 42) {
                        constraint.layout.verticalChainStyle = i3;
                    } else if (i2 == 61) {
                        constraint.layout.circleConstraint = i3;
                    } else if (i2 == 62) {
                        constraint.layout.circleRadius = i3;
                    } else if (i2 == 72) {
                        constraint.layout.mBarrierDirection = i3;
                    } else if (i2 == 73) {
                        constraint.layout.mBarrierMargin = i3;
                    } else if (i2 == 2) {
                        constraint.layout.bottomMargin = i3;
                    } else if (i2 == 31) {
                        constraint.layout.startMargin = i3;
                    } else if (i2 == 34) {
                        constraint.layout.topMargin = i3;
                    } else if (i2 == 38) {
                        constraint.a = i3;
                    } else if (i2 == 64) {
                        constraint.motion.mAnimateRelativeTo = i3;
                    } else if (i2 == 66) {
                        constraint.motion.mDrawPath = i3;
                    } else if (i2 == 76) {
                        constraint.motion.mPathMotionArc = i3;
                    } else if (i2 == 78) {
                        constraint.propertySet.mVisibilityMode = i3;
                    } else if (i2 == 97) {
                        constraint.layout.mWrapBehavior = i3;
                    } else if (i2 == 93) {
                        constraint.layout.baselineMargin = i3;
                    } else if (i2 != 94) {
                        switch (i2) {
                            case 11:
                                constraint.layout.goneBottomMargin = i3;
                                break;
                            case 12:
                                constraint.layout.goneEndMargin = i3;
                                break;
                            case 13:
                                constraint.layout.goneLeftMargin = i3;
                                break;
                            case 14:
                                constraint.layout.goneRightMargin = i3;
                                break;
                            case 15:
                                constraint.layout.goneStartMargin = i3;
                                break;
                            case 16:
                                constraint.layout.goneTopMargin = i3;
                                break;
                            case 17:
                                constraint.layout.guideBegin = i3;
                                break;
                            case 18:
                                constraint.layout.guideEnd = i3;
                                break;
                            default:
                                switch (i2) {
                                    case 21:
                                        constraint.layout.mHeight = i3;
                                        break;
                                    case 22:
                                        constraint.propertySet.visibility = i3;
                                        break;
                                    case 23:
                                        constraint.layout.mWidth = i3;
                                        break;
                                    case 24:
                                        constraint.layout.leftMargin = i3;
                                        break;
                                    default:
                                        switch (i2) {
                                            case 54:
                                                constraint.layout.widthDefault = i3;
                                                break;
                                            case 55:
                                                constraint.layout.heightDefault = i3;
                                                break;
                                            case 56:
                                                constraint.layout.widthMax = i3;
                                                break;
                                            case 57:
                                                constraint.layout.heightMax = i3;
                                                break;
                                            case 58:
                                                constraint.layout.widthMin = i3;
                                                break;
                                            case 59:
                                                constraint.layout.heightMin = i3;
                                                break;
                                            default:
                                                switch (i2) {
                                                    case 82:
                                                        constraint.motion.mAnimateCircleAngleTo = i3;
                                                        break;
                                                    case 83:
                                                        constraint.transform.transformPivotTarget = i3;
                                                        break;
                                                    case 84:
                                                        constraint.motion.mQuantizeMotionSteps = i3;
                                                        break;
                                                    default:
                                                        switch (i2) {
                                                            case 87:
                                                                break;
                                                            case 88:
                                                                constraint.motion.mQuantizeInterpolatorType = i3;
                                                                break;
                                                            case 89:
                                                                constraint.motion.mQuantizeInterpolatorID = i3;
                                                                break;
                                                            default:
                                                                Log.w("ConstraintSet", "Unknown attribute 0x");
                                                                break;
                                                        }
                                                        break;
                                                }
                                                break;
                                        }
                                        break;
                                }
                                break;
                        }
                    } else {
                        constraint.layout.goneBaselineMargin = i3;
                    }
                }
                for (int i5 = 0; i5 < this.f; i5++) {
                    int i6 = this.d[i5];
                    float f = this.e[i5];
                    int i7 = ConstraintSet.ROTATE_NONE;
                    if (i6 == 19) {
                        constraint.layout.guidePercent = f;
                    } else if (i6 == 20) {
                        constraint.layout.horizontalBias = f;
                    } else if (i6 == 37) {
                        constraint.layout.verticalBias = f;
                    } else if (i6 == 60) {
                        constraint.transform.rotation = f;
                    } else if (i6 == 63) {
                        constraint.layout.circleAngle = f;
                    } else if (i6 == 79) {
                        constraint.motion.mMotionStagger = f;
                    } else if (i6 == 85) {
                        constraint.motion.mQuantizeMotionPhase = f;
                    } else if (i6 != 87) {
                        if (i6 == 39) {
                            constraint.layout.horizontalWeight = f;
                        } else if (i6 != 40) {
                            switch (i6) {
                                case 43:
                                    constraint.propertySet.alpha = f;
                                    break;
                                case 44:
                                    Transform transform = constraint.transform;
                                    transform.elevation = f;
                                    transform.applyElevation = true;
                                    break;
                                case 45:
                                    constraint.transform.rotationX = f;
                                    break;
                                case 46:
                                    constraint.transform.rotationY = f;
                                    break;
                                case 47:
                                    constraint.transform.scaleX = f;
                                    break;
                                case 48:
                                    constraint.transform.scaleY = f;
                                    break;
                                case 49:
                                    constraint.transform.transformPivotX = f;
                                    break;
                                case 50:
                                    constraint.transform.transformPivotY = f;
                                    break;
                                case 51:
                                    constraint.transform.translationX = f;
                                    break;
                                case 52:
                                    constraint.transform.translationY = f;
                                    break;
                                case 53:
                                    constraint.transform.translationZ = f;
                                    break;
                                default:
                                    switch (i6) {
                                        case 67:
                                            constraint.motion.mPathRotate = f;
                                            break;
                                        case 68:
                                            constraint.propertySet.mProgress = f;
                                            break;
                                        case 69:
                                            constraint.layout.widthPercent = f;
                                            break;
                                        case 70:
                                            constraint.layout.heightPercent = f;
                                            break;
                                        default:
                                            Log.w("ConstraintSet", "Unknown attribute 0x");
                                            break;
                                    }
                                    break;
                            }
                        } else {
                            constraint.layout.verticalWeight = f;
                        }
                    }
                }
                for (int i8 = 0; i8 < this.i; i8++) {
                    int i9 = this.g[i8];
                    String str = this.h[i8];
                    int i10 = ConstraintSet.ROTATE_NONE;
                    if (i9 == 5) {
                        constraint.layout.dimensionRatio = str;
                    } else if (i9 == 65) {
                        constraint.motion.mTransitionEasing = str;
                    } else if (i9 == 74) {
                        Layout layout = constraint.layout;
                        layout.mReferenceIdString = str;
                        layout.mReferenceIds = null;
                    } else if (i9 == 77) {
                        constraint.layout.mConstraintTag = str;
                    } else if (i9 != 87) {
                        if (i9 != 90) {
                            Log.w("ConstraintSet", "Unknown attribute 0x");
                        } else {
                            constraint.motion.mQuantizeInterpolatorString = str;
                        }
                    }
                }
                for (int i11 = 0; i11 < this.l; i11++) {
                    int i12 = this.j[i11];
                    boolean z = this.k[i11];
                    int i13 = ConstraintSet.ROTATE_NONE;
                    if (i12 == 44) {
                        constraint.transform.applyElevation = z;
                    } else if (i12 == 75) {
                        constraint.layout.mBarrierAllowsGoneWidgets = z;
                    } else if (i12 != 87) {
                        if (i12 == 80) {
                            constraint.layout.constrainedWidth = z;
                        } else if (i12 != 81) {
                            Log.w("ConstraintSet", "Unknown attribute 0x");
                        } else {
                            constraint.layout.constrainedHeight = z;
                        }
                    }
                }
            }
        }

        public final void a(int i, ConstraintLayout.LayoutParams layoutParams) {
            this.a = i;
            Layout layout = this.layout;
            layout.leftToLeft = layoutParams.leftToLeft;
            layout.leftToRight = layoutParams.leftToRight;
            layout.rightToLeft = layoutParams.rightToLeft;
            layout.rightToRight = layoutParams.rightToRight;
            layout.topToTop = layoutParams.topToTop;
            layout.topToBottom = layoutParams.topToBottom;
            layout.bottomToTop = layoutParams.bottomToTop;
            layout.bottomToBottom = layoutParams.bottomToBottom;
            layout.baselineToBaseline = layoutParams.baselineToBaseline;
            layout.baselineToTop = layoutParams.baselineToTop;
            layout.baselineToBottom = layoutParams.baselineToBottom;
            layout.startToEnd = layoutParams.startToEnd;
            layout.startToStart = layoutParams.startToStart;
            layout.endToStart = layoutParams.endToStart;
            layout.endToEnd = layoutParams.endToEnd;
            layout.horizontalBias = layoutParams.horizontalBias;
            layout.verticalBias = layoutParams.verticalBias;
            layout.dimensionRatio = layoutParams.dimensionRatio;
            layout.circleConstraint = layoutParams.circleConstraint;
            layout.circleRadius = layoutParams.circleRadius;
            layout.circleAngle = layoutParams.circleAngle;
            layout.editorAbsoluteX = layoutParams.editorAbsoluteX;
            layout.editorAbsoluteY = layoutParams.editorAbsoluteY;
            layout.orientation = layoutParams.orientation;
            layout.guidePercent = layoutParams.guidePercent;
            layout.guideBegin = layoutParams.guideBegin;
            layout.guideEnd = layoutParams.guideEnd;
            layout.mWidth = ((ViewGroup.MarginLayoutParams) layoutParams).width;
            layout.mHeight = ((ViewGroup.MarginLayoutParams) layoutParams).height;
            layout.leftMargin = ((ViewGroup.MarginLayoutParams) layoutParams).leftMargin;
            layout.rightMargin = ((ViewGroup.MarginLayoutParams) layoutParams).rightMargin;
            layout.topMargin = ((ViewGroup.MarginLayoutParams) layoutParams).topMargin;
            layout.bottomMargin = ((ViewGroup.MarginLayoutParams) layoutParams).bottomMargin;
            layout.baselineMargin = layoutParams.baselineMargin;
            layout.verticalWeight = layoutParams.verticalWeight;
            layout.horizontalWeight = layoutParams.horizontalWeight;
            layout.verticalChainStyle = layoutParams.verticalChainStyle;
            layout.horizontalChainStyle = layoutParams.horizontalChainStyle;
            layout.constrainedWidth = layoutParams.constrainedWidth;
            layout.constrainedHeight = layoutParams.constrainedHeight;
            layout.widthDefault = layoutParams.matchConstraintDefaultWidth;
            layout.heightDefault = layoutParams.matchConstraintDefaultHeight;
            layout.widthMax = layoutParams.matchConstraintMaxWidth;
            layout.heightMax = layoutParams.matchConstraintMaxHeight;
            layout.widthMin = layoutParams.matchConstraintMinWidth;
            layout.heightMin = layoutParams.matchConstraintMinHeight;
            layout.widthPercent = layoutParams.matchConstraintPercentWidth;
            layout.heightPercent = layoutParams.matchConstraintPercentHeight;
            layout.mConstraintTag = layoutParams.constraintTag;
            layout.goneTopMargin = layoutParams.goneTopMargin;
            layout.goneBottomMargin = layoutParams.goneBottomMargin;
            layout.goneLeftMargin = layoutParams.goneLeftMargin;
            layout.goneRightMargin = layoutParams.goneRightMargin;
            layout.goneStartMargin = layoutParams.goneStartMargin;
            layout.goneEndMargin = layoutParams.goneEndMargin;
            layout.goneBaselineMargin = layoutParams.goneBaselineMargin;
            layout.mWrapBehavior = layoutParams.wrapBehaviorInParent;
            layout.endMargin = layoutParams.getMarginEnd();
            this.layout.startMargin = layoutParams.getMarginStart();
        }

        public void applyDelta(Constraint constraint) {
            Delta delta = this.c;
            if (delta != null) {
                delta.e(constraint);
            }
        }

        public void applyTo(ConstraintLayout.LayoutParams layoutParams) {
            Layout layout = this.layout;
            layoutParams.leftToLeft = layout.leftToLeft;
            layoutParams.leftToRight = layout.leftToRight;
            layoutParams.rightToLeft = layout.rightToLeft;
            layoutParams.rightToRight = layout.rightToRight;
            layoutParams.topToTop = layout.topToTop;
            layoutParams.topToBottom = layout.topToBottom;
            layoutParams.bottomToTop = layout.bottomToTop;
            layoutParams.bottomToBottom = layout.bottomToBottom;
            layoutParams.baselineToBaseline = layout.baselineToBaseline;
            layoutParams.baselineToTop = layout.baselineToTop;
            layoutParams.baselineToBottom = layout.baselineToBottom;
            layoutParams.startToEnd = layout.startToEnd;
            layoutParams.startToStart = layout.startToStart;
            layoutParams.endToStart = layout.endToStart;
            layoutParams.endToEnd = layout.endToEnd;
            ((ViewGroup.MarginLayoutParams) layoutParams).leftMargin = layout.leftMargin;
            ((ViewGroup.MarginLayoutParams) layoutParams).rightMargin = layout.rightMargin;
            ((ViewGroup.MarginLayoutParams) layoutParams).topMargin = layout.topMargin;
            ((ViewGroup.MarginLayoutParams) layoutParams).bottomMargin = layout.bottomMargin;
            layoutParams.goneStartMargin = layout.goneStartMargin;
            layoutParams.goneEndMargin = layout.goneEndMargin;
            layoutParams.goneTopMargin = layout.goneTopMargin;
            layoutParams.goneBottomMargin = layout.goneBottomMargin;
            layoutParams.horizontalBias = layout.horizontalBias;
            layoutParams.verticalBias = layout.verticalBias;
            layoutParams.circleConstraint = layout.circleConstraint;
            layoutParams.circleRadius = layout.circleRadius;
            layoutParams.circleAngle = layout.circleAngle;
            layoutParams.dimensionRatio = layout.dimensionRatio;
            layoutParams.editorAbsoluteX = layout.editorAbsoluteX;
            layoutParams.editorAbsoluteY = layout.editorAbsoluteY;
            layoutParams.verticalWeight = layout.verticalWeight;
            layoutParams.horizontalWeight = layout.horizontalWeight;
            layoutParams.verticalChainStyle = layout.verticalChainStyle;
            layoutParams.horizontalChainStyle = layout.horizontalChainStyle;
            layoutParams.constrainedWidth = layout.constrainedWidth;
            layoutParams.constrainedHeight = layout.constrainedHeight;
            layoutParams.matchConstraintDefaultWidth = layout.widthDefault;
            layoutParams.matchConstraintDefaultHeight = layout.heightDefault;
            layoutParams.matchConstraintMaxWidth = layout.widthMax;
            layoutParams.matchConstraintMaxHeight = layout.heightMax;
            layoutParams.matchConstraintMinWidth = layout.widthMin;
            layoutParams.matchConstraintMinHeight = layout.heightMin;
            layoutParams.matchConstraintPercentWidth = layout.widthPercent;
            layoutParams.matchConstraintPercentHeight = layout.heightPercent;
            layoutParams.orientation = layout.orientation;
            layoutParams.guidePercent = layout.guidePercent;
            layoutParams.guideBegin = layout.guideBegin;
            layoutParams.guideEnd = layout.guideEnd;
            ((ViewGroup.MarginLayoutParams) layoutParams).width = layout.mWidth;
            ((ViewGroup.MarginLayoutParams) layoutParams).height = layout.mHeight;
            String str = layout.mConstraintTag;
            if (str != null) {
                layoutParams.constraintTag = str;
            }
            layoutParams.wrapBehaviorInParent = layout.mWrapBehavior;
            layoutParams.setMarginStart(layout.startMargin);
            layoutParams.setMarginEnd(this.layout.endMargin);
            layoutParams.validate();
        }

        public final void b(int i, Constraints.LayoutParams layoutParams) {
            a(i, layoutParams);
            this.propertySet.alpha = layoutParams.alpha;
            Transform transform = this.transform;
            transform.rotation = layoutParams.rotation;
            transform.rotationX = layoutParams.rotationX;
            transform.rotationY = layoutParams.rotationY;
            transform.scaleX = layoutParams.scaleX;
            transform.scaleY = layoutParams.scaleY;
            transform.transformPivotX = layoutParams.transformPivotX;
            transform.transformPivotY = layoutParams.transformPivotY;
            transform.translationX = layoutParams.translationX;
            transform.translationY = layoutParams.translationY;
            transform.translationZ = layoutParams.translationZ;
            transform.elevation = layoutParams.elevation;
            transform.applyElevation = layoutParams.applyElevation;
        }

        public final ConstraintAttribute c(String str, ConstraintAttribute.AttributeType attributeType) {
            if (!this.mCustomConstraints.containsKey(str)) {
                ConstraintAttribute constraintAttribute = new ConstraintAttribute(str, attributeType);
                this.mCustomConstraints.put(str, constraintAttribute);
                return constraintAttribute;
            }
            ConstraintAttribute constraintAttribute2 = this.mCustomConstraints.get(str);
            if (constraintAttribute2.getType() == attributeType) {
                return constraintAttribute2;
            }
            cs.a(constraintAttribute2.getType().name(), "ConstraintAttribute is already a ");
            return null;
        }

        /* JADX INFO: renamed from: clone, reason: merged with bridge method [inline-methods] */
        public Constraint m5clone() {
            Constraint constraint = new Constraint();
            constraint.layout.copyFrom(this.layout);
            constraint.motion.copyFrom(this.motion);
            constraint.propertySet.copyFrom(this.propertySet);
            constraint.transform.copyFrom(this.transform);
            constraint.a = this.a;
            constraint.c = this.c;
            return constraint;
        }

        public void printDelta(String str) {
            Delta delta = this.c;
            if (delta == null) {
                Log.v(str, "DELTA IS NULL");
                return;
            }
            Log.v(str, "int");
            for (int i = 0; i < delta.c; i++) {
                Log.v(str, delta.a[i] + " = " + delta.b[i]);
            }
            Log.v(str, TypedValues.Custom.S_FLOAT);
            for (int i2 = 0; i2 < delta.f; i2++) {
                Log.v(str, delta.d[i2] + " = " + delta.e[i2]);
            }
            Log.v(str, "strings");
            for (int i3 = 0; i3 < delta.i; i3++) {
                Log.v(str, delta.g[i3] + " = " + delta.h[i3]);
            }
            Log.v(str, TypedValues.Custom.S_BOOLEAN);
            for (int i4 = 0; i4 < delta.l; i4++) {
                Log.v(str, delta.j[i4] + " = " + delta.k[i4]);
            }
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Layout {
        public static final int UNSET = -1;
        public static final int UNSET_GONE_MARGIN = Integer.MIN_VALUE;
        public static final SparseIntArray a;
        public String mConstraintTag;
        public int mHeight;
        public String mReferenceIdString;
        public int[] mReferenceIds;
        public int mWidth;
        public boolean mIsGuideline = false;
        public boolean mApply = false;
        public boolean mOverride = false;
        public int guideBegin = -1;
        public int guideEnd = -1;
        public float guidePercent = -1.0f;
        public boolean guidelineUseRtl = true;
        public int leftToLeft = -1;
        public int leftToRight = -1;
        public int rightToLeft = -1;
        public int rightToRight = -1;
        public int topToTop = -1;
        public int topToBottom = -1;
        public int bottomToTop = -1;
        public int bottomToBottom = -1;
        public int baselineToBaseline = -1;
        public int baselineToTop = -1;
        public int baselineToBottom = -1;
        public int startToEnd = -1;
        public int startToStart = -1;
        public int endToStart = -1;
        public int endToEnd = -1;
        public float horizontalBias = 0.5f;
        public float verticalBias = 0.5f;
        public String dimensionRatio = null;
        public int circleConstraint = -1;
        public int circleRadius = 0;
        public float circleAngle = qf.HUE_RED;
        public int editorAbsoluteX = -1;
        public int editorAbsoluteY = -1;
        public int orientation = -1;
        public int leftMargin = 0;
        public int rightMargin = 0;
        public int topMargin = 0;
        public int bottomMargin = 0;
        public int endMargin = 0;
        public int startMargin = 0;
        public int baselineMargin = 0;
        public int goneLeftMargin = Integer.MIN_VALUE;
        public int goneTopMargin = Integer.MIN_VALUE;
        public int goneRightMargin = Integer.MIN_VALUE;
        public int goneBottomMargin = Integer.MIN_VALUE;
        public int goneEndMargin = Integer.MIN_VALUE;
        public int goneStartMargin = Integer.MIN_VALUE;
        public int goneBaselineMargin = Integer.MIN_VALUE;
        public float verticalWeight = -1.0f;
        public float horizontalWeight = -1.0f;
        public int horizontalChainStyle = 0;
        public int verticalChainStyle = 0;
        public int widthDefault = 0;
        public int heightDefault = 0;
        public int widthMax = 0;
        public int heightMax = 0;
        public int widthMin = 0;
        public int heightMin = 0;
        public float widthPercent = 1.0f;
        public float heightPercent = 1.0f;
        public int mBarrierDirection = -1;
        public int mBarrierMargin = 0;
        public int mHelperType = -1;
        public boolean constrainedWidth = false;
        public boolean constrainedHeight = false;
        public boolean mBarrierAllowsGoneWidgets = true;
        public int mWrapBehavior = 0;

        static {
            SparseIntArray sparseIntArray = new SparseIntArray();
            a = sparseIntArray;
            sparseIntArray.append(gi1.Layout_layout_constraintLeft_toLeftOf, 24);
            sparseIntArray.append(gi1.Layout_layout_constraintLeft_toRightOf, 25);
            sparseIntArray.append(gi1.Layout_layout_constraintRight_toLeftOf, 28);
            sparseIntArray.append(gi1.Layout_layout_constraintRight_toRightOf, 29);
            sparseIntArray.append(gi1.Layout_layout_constraintTop_toTopOf, 35);
            sparseIntArray.append(gi1.Layout_layout_constraintTop_toBottomOf, 34);
            sparseIntArray.append(gi1.Layout_layout_constraintBottom_toTopOf, 4);
            sparseIntArray.append(gi1.Layout_layout_constraintBottom_toBottomOf, 3);
            sparseIntArray.append(gi1.Layout_layout_constraintBaseline_toBaselineOf, 1);
            sparseIntArray.append(gi1.Layout_layout_editor_absoluteX, 6);
            sparseIntArray.append(gi1.Layout_layout_editor_absoluteY, 7);
            sparseIntArray.append(gi1.Layout_layout_constraintGuide_begin, 17);
            sparseIntArray.append(gi1.Layout_layout_constraintGuide_end, 18);
            sparseIntArray.append(gi1.Layout_layout_constraintGuide_percent, 19);
            int i = gi1.Layout_guidelineUseRtl;
            sparseIntArray.append(i, 90);
            sparseIntArray.append(gi1.Layout_android_orientation, 26);
            sparseIntArray.append(gi1.Layout_layout_constraintStart_toEndOf, 31);
            sparseIntArray.append(gi1.Layout_layout_constraintStart_toStartOf, 32);
            sparseIntArray.append(gi1.Layout_layout_constraintEnd_toStartOf, 10);
            sparseIntArray.append(gi1.Layout_layout_constraintEnd_toEndOf, 9);
            sparseIntArray.append(gi1.Layout_layout_goneMarginLeft, 13);
            sparseIntArray.append(gi1.Layout_layout_goneMarginTop, 16);
            sparseIntArray.append(gi1.Layout_layout_goneMarginRight, 14);
            sparseIntArray.append(gi1.Layout_layout_goneMarginBottom, 11);
            sparseIntArray.append(gi1.Layout_layout_goneMarginStart, 15);
            sparseIntArray.append(gi1.Layout_layout_goneMarginEnd, 12);
            sparseIntArray.append(gi1.Layout_layout_constraintVertical_weight, 38);
            sparseIntArray.append(gi1.Layout_layout_constraintHorizontal_weight, 37);
            sparseIntArray.append(gi1.Layout_layout_constraintHorizontal_chainStyle, 39);
            sparseIntArray.append(gi1.Layout_layout_constraintVertical_chainStyle, 40);
            sparseIntArray.append(gi1.Layout_layout_constraintHorizontal_bias, 20);
            sparseIntArray.append(gi1.Layout_layout_constraintVertical_bias, 36);
            sparseIntArray.append(gi1.Layout_layout_constraintDimensionRatio, 5);
            sparseIntArray.append(gi1.Layout_layout_constraintLeft_creator, 91);
            sparseIntArray.append(gi1.Layout_layout_constraintTop_creator, 91);
            sparseIntArray.append(gi1.Layout_layout_constraintRight_creator, 91);
            sparseIntArray.append(gi1.Layout_layout_constraintBottom_creator, 91);
            sparseIntArray.append(gi1.Layout_layout_constraintBaseline_creator, 91);
            sparseIntArray.append(gi1.Layout_android_layout_marginLeft, 23);
            sparseIntArray.append(gi1.Layout_android_layout_marginRight, 27);
            sparseIntArray.append(gi1.Layout_android_layout_marginStart, 30);
            sparseIntArray.append(gi1.Layout_android_layout_marginEnd, 8);
            sparseIntArray.append(gi1.Layout_android_layout_marginTop, 33);
            sparseIntArray.append(gi1.Layout_android_layout_marginBottom, 2);
            sparseIntArray.append(gi1.Layout_android_layout_width, 22);
            sparseIntArray.append(gi1.Layout_android_layout_height, 21);
            int i2 = gi1.Layout_layout_constraintWidth;
            sparseIntArray.append(i2, 41);
            int i3 = gi1.Layout_layout_constraintHeight;
            sparseIntArray.append(i3, 42);
            sparseIntArray.append(gi1.Layout_layout_constrainedWidth, 87);
            sparseIntArray.append(gi1.Layout_layout_constrainedHeight, 88);
            sparseIntArray.append(gi1.Layout_layout_wrapBehaviorInParent, 76);
            sparseIntArray.append(gi1.Layout_layout_constraintCircle, 61);
            sparseIntArray.append(gi1.Layout_layout_constraintCircleRadius, 62);
            sparseIntArray.append(gi1.Layout_layout_constraintCircleAngle, 63);
            sparseIntArray.append(gi1.Layout_layout_constraintWidth_percent, 69);
            sparseIntArray.append(gi1.Layout_layout_constraintHeight_percent, 70);
            sparseIntArray.append(gi1.Layout_chainUseRtl, 71);
            sparseIntArray.append(gi1.Layout_barrierDirection, 72);
            sparseIntArray.append(gi1.Layout_barrierMargin, 73);
            sparseIntArray.append(gi1.Layout_constraint_referenced_ids, 74);
            sparseIntArray.append(gi1.Layout_barrierAllowsGoneWidgets, 75);
            int i4 = gi1.Layout_layout_constraintWidth_max;
            sparseIntArray.append(i4, 84);
            sparseIntArray.append(gi1.Layout_layout_constraintWidth_min, 86);
            sparseIntArray.append(i4, 83);
            sparseIntArray.append(gi1.Layout_layout_constraintHeight_min, 85);
            sparseIntArray.append(i2, 87);
            sparseIntArray.append(i3, 88);
            sparseIntArray.append(gi1.ConstraintLayout_Layout_layout_constraintTag, 89);
            sparseIntArray.append(i, 90);
        }

        public final void a(Context context, AttributeSet attributeSet) {
            TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, gi1.Layout);
            this.mApply = true;
            int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
            for (int i = 0; i < indexCount; i++) {
                int index = typedArrayObtainStyledAttributes.getIndex(i);
                SparseIntArray sparseIntArray = a;
                int i2 = sparseIntArray.get(index);
                switch (i2) {
                    case 1:
                        this.baselineToBaseline = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.baselineToBaseline);
                        break;
                    case 2:
                        this.bottomMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.bottomMargin);
                        break;
                    case 3:
                        this.bottomToBottom = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.bottomToBottom);
                        break;
                    case 4:
                        this.bottomToTop = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.bottomToTop);
                        break;
                    case 5:
                        this.dimensionRatio = typedArrayObtainStyledAttributes.getString(index);
                        break;
                    case 6:
                        this.editorAbsoluteX = typedArrayObtainStyledAttributes.getDimensionPixelOffset(index, this.editorAbsoluteX);
                        break;
                    case 7:
                        this.editorAbsoluteY = typedArrayObtainStyledAttributes.getDimensionPixelOffset(index, this.editorAbsoluteY);
                        break;
                    case 8:
                        this.endMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.endMargin);
                        break;
                    case 9:
                        this.endToEnd = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.endToEnd);
                        break;
                    case 10:
                        this.endToStart = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.endToStart);
                        break;
                    case 11:
                        this.goneBottomMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.goneBottomMargin);
                        break;
                    case 12:
                        this.goneEndMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.goneEndMargin);
                        break;
                    case 13:
                        this.goneLeftMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.goneLeftMargin);
                        break;
                    case 14:
                        this.goneRightMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.goneRightMargin);
                        break;
                    case 15:
                        this.goneStartMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.goneStartMargin);
                        break;
                    case 16:
                        this.goneTopMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.goneTopMargin);
                        break;
                    case 17:
                        this.guideBegin = typedArrayObtainStyledAttributes.getDimensionPixelOffset(index, this.guideBegin);
                        break;
                    case 18:
                        this.guideEnd = typedArrayObtainStyledAttributes.getDimensionPixelOffset(index, this.guideEnd);
                        break;
                    case 19:
                        this.guidePercent = typedArrayObtainStyledAttributes.getFloat(index, this.guidePercent);
                        break;
                    case 20:
                        this.horizontalBias = typedArrayObtainStyledAttributes.getFloat(index, this.horizontalBias);
                        break;
                    case 21:
                        this.mHeight = typedArrayObtainStyledAttributes.getLayoutDimension(index, this.mHeight);
                        break;
                    case 22:
                        this.mWidth = typedArrayObtainStyledAttributes.getLayoutDimension(index, this.mWidth);
                        break;
                    case 23:
                        this.leftMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.leftMargin);
                        break;
                    case 24:
                        this.leftToLeft = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.leftToLeft);
                        break;
                    case 25:
                        this.leftToRight = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.leftToRight);
                        break;
                    case 26:
                        this.orientation = typedArrayObtainStyledAttributes.getInt(index, this.orientation);
                        break;
                    case 27:
                        this.rightMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.rightMargin);
                        break;
                    case 28:
                        this.rightToLeft = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.rightToLeft);
                        break;
                    case 29:
                        this.rightToRight = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.rightToRight);
                        break;
                    case 30:
                        this.startMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.startMargin);
                        break;
                    case 31:
                        this.startToEnd = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.startToEnd);
                        break;
                    case 32:
                        this.startToStart = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.startToStart);
                        break;
                    case 33:
                        this.topMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.topMargin);
                        break;
                    case 34:
                        this.topToBottom = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.topToBottom);
                        break;
                    case 35:
                        this.topToTop = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.topToTop);
                        break;
                    case 36:
                        this.verticalBias = typedArrayObtainStyledAttributes.getFloat(index, this.verticalBias);
                        break;
                    case 37:
                        this.horizontalWeight = typedArrayObtainStyledAttributes.getFloat(index, this.horizontalWeight);
                        break;
                    case 38:
                        this.verticalWeight = typedArrayObtainStyledAttributes.getFloat(index, this.verticalWeight);
                        break;
                    case 39:
                        this.horizontalChainStyle = typedArrayObtainStyledAttributes.getInt(index, this.horizontalChainStyle);
                        break;
                    case 40:
                        this.verticalChainStyle = typedArrayObtainStyledAttributes.getInt(index, this.verticalChainStyle);
                        break;
                    case 41:
                        ConstraintSet.g(this, typedArrayObtainStyledAttributes, index, 0);
                        break;
                    case 42:
                        ConstraintSet.g(this, typedArrayObtainStyledAttributes, index, 1);
                        break;
                    default:
                        switch (i2) {
                            case 61:
                                this.circleConstraint = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.circleConstraint);
                                break;
                            case 62:
                                this.circleRadius = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.circleRadius);
                                break;
                            case 63:
                                this.circleAngle = typedArrayObtainStyledAttributes.getFloat(index, this.circleAngle);
                                break;
                            default:
                                switch (i2) {
                                    case 69:
                                        this.widthPercent = typedArrayObtainStyledAttributes.getFloat(index, 1.0f);
                                        break;
                                    case 70:
                                        this.heightPercent = typedArrayObtainStyledAttributes.getFloat(index, 1.0f);
                                        break;
                                    case 71:
                                        Log.e("ConstraintSet", "CURRENTLY UNSUPPORTED");
                                        break;
                                    case 72:
                                        this.mBarrierDirection = typedArrayObtainStyledAttributes.getInt(index, this.mBarrierDirection);
                                        break;
                                    case 73:
                                        this.mBarrierMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.mBarrierMargin);
                                        break;
                                    case 74:
                                        this.mReferenceIdString = typedArrayObtainStyledAttributes.getString(index);
                                        break;
                                    case 75:
                                        this.mBarrierAllowsGoneWidgets = typedArrayObtainStyledAttributes.getBoolean(index, this.mBarrierAllowsGoneWidgets);
                                        break;
                                    case 76:
                                        this.mWrapBehavior = typedArrayObtainStyledAttributes.getInt(index, this.mWrapBehavior);
                                        break;
                                    case 77:
                                        this.baselineToTop = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.baselineToTop);
                                        break;
                                    case 78:
                                        this.baselineToBottom = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.baselineToBottom);
                                        break;
                                    case 79:
                                        this.goneBaselineMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.goneBaselineMargin);
                                        break;
                                    case 80:
                                        this.baselineMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.baselineMargin);
                                        break;
                                    case 81:
                                        this.widthDefault = typedArrayObtainStyledAttributes.getInt(index, this.widthDefault);
                                        break;
                                    case 82:
                                        this.heightDefault = typedArrayObtainStyledAttributes.getInt(index, this.heightDefault);
                                        break;
                                    case 83:
                                        this.heightMax = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.heightMax);
                                        break;
                                    case 84:
                                        this.widthMax = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.widthMax);
                                        break;
                                    case 85:
                                        this.heightMin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.heightMin);
                                        break;
                                    case 86:
                                        this.widthMin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, this.widthMin);
                                        break;
                                    case 87:
                                        this.constrainedWidth = typedArrayObtainStyledAttributes.getBoolean(index, this.constrainedWidth);
                                        break;
                                    case 88:
                                        this.constrainedHeight = typedArrayObtainStyledAttributes.getBoolean(index, this.constrainedHeight);
                                        break;
                                    case 89:
                                        this.mConstraintTag = typedArrayObtainStyledAttributes.getString(index);
                                        break;
                                    case 90:
                                        this.guidelineUseRtl = typedArrayObtainStyledAttributes.getBoolean(index, this.guidelineUseRtl);
                                        break;
                                    case 91:
                                        Log.w("ConstraintSet", "unused attribute 0x" + Integer.toHexString(index) + "   " + sparseIntArray.get(index));
                                        break;
                                    default:
                                        Log.w("ConstraintSet", "Unknown attribute 0x" + Integer.toHexString(index) + "   " + sparseIntArray.get(index));
                                        break;
                                }
                                break;
                        }
                        break;
                }
            }
            typedArrayObtainStyledAttributes.recycle();
        }

        public void copyFrom(Layout layout) {
            this.mIsGuideline = layout.mIsGuideline;
            this.mWidth = layout.mWidth;
            this.mApply = layout.mApply;
            this.mHeight = layout.mHeight;
            this.guideBegin = layout.guideBegin;
            this.guideEnd = layout.guideEnd;
            this.guidePercent = layout.guidePercent;
            this.guidelineUseRtl = layout.guidelineUseRtl;
            this.leftToLeft = layout.leftToLeft;
            this.leftToRight = layout.leftToRight;
            this.rightToLeft = layout.rightToLeft;
            this.rightToRight = layout.rightToRight;
            this.topToTop = layout.topToTop;
            this.topToBottom = layout.topToBottom;
            this.bottomToTop = layout.bottomToTop;
            this.bottomToBottom = layout.bottomToBottom;
            this.baselineToBaseline = layout.baselineToBaseline;
            this.baselineToTop = layout.baselineToTop;
            this.baselineToBottom = layout.baselineToBottom;
            this.startToEnd = layout.startToEnd;
            this.startToStart = layout.startToStart;
            this.endToStart = layout.endToStart;
            this.endToEnd = layout.endToEnd;
            this.horizontalBias = layout.horizontalBias;
            this.verticalBias = layout.verticalBias;
            this.dimensionRatio = layout.dimensionRatio;
            this.circleConstraint = layout.circleConstraint;
            this.circleRadius = layout.circleRadius;
            this.circleAngle = layout.circleAngle;
            this.editorAbsoluteX = layout.editorAbsoluteX;
            this.editorAbsoluteY = layout.editorAbsoluteY;
            this.orientation = layout.orientation;
            this.leftMargin = layout.leftMargin;
            this.rightMargin = layout.rightMargin;
            this.topMargin = layout.topMargin;
            this.bottomMargin = layout.bottomMargin;
            this.endMargin = layout.endMargin;
            this.startMargin = layout.startMargin;
            this.baselineMargin = layout.baselineMargin;
            this.goneLeftMargin = layout.goneLeftMargin;
            this.goneTopMargin = layout.goneTopMargin;
            this.goneRightMargin = layout.goneRightMargin;
            this.goneBottomMargin = layout.goneBottomMargin;
            this.goneEndMargin = layout.goneEndMargin;
            this.goneStartMargin = layout.goneStartMargin;
            this.goneBaselineMargin = layout.goneBaselineMargin;
            this.verticalWeight = layout.verticalWeight;
            this.horizontalWeight = layout.horizontalWeight;
            this.horizontalChainStyle = layout.horizontalChainStyle;
            this.verticalChainStyle = layout.verticalChainStyle;
            this.widthDefault = layout.widthDefault;
            this.heightDefault = layout.heightDefault;
            this.widthMax = layout.widthMax;
            this.heightMax = layout.heightMax;
            this.widthMin = layout.widthMin;
            this.heightMin = layout.heightMin;
            this.widthPercent = layout.widthPercent;
            this.heightPercent = layout.heightPercent;
            this.mBarrierDirection = layout.mBarrierDirection;
            this.mBarrierMargin = layout.mBarrierMargin;
            this.mHelperType = layout.mHelperType;
            this.mConstraintTag = layout.mConstraintTag;
            int[] iArr = layout.mReferenceIds;
            if (iArr == null || layout.mReferenceIdString != null) {
                this.mReferenceIds = null;
            } else {
                this.mReferenceIds = Arrays.copyOf(iArr, iArr.length);
            }
            this.mReferenceIdString = layout.mReferenceIdString;
            this.constrainedWidth = layout.constrainedWidth;
            this.constrainedHeight = layout.constrainedHeight;
            this.mBarrierAllowsGoneWidgets = layout.mBarrierAllowsGoneWidgets;
            this.mWrapBehavior = layout.mWrapBehavior;
        }

        public void dump(MotionScene motionScene, StringBuilder sb) {
            Field[] declaredFields = getClass().getDeclaredFields();
            sb.append("\n");
            for (Field field : declaredFields) {
                String name = field.getName();
                if (!Modifier.isStatic(field.getModifiers())) {
                    try {
                        Object obj = field.get(this);
                        Class<?> type = field.getType();
                        if (type == Integer.TYPE) {
                            Integer num = (Integer) obj;
                            if (num.intValue() != -1) {
                                Object objLookUpConstraintName = motionScene.lookUpConstraintName(num.intValue());
                                sb.append("    ");
                                sb.append(name);
                                sb.append(" = \"");
                                sb.append(objLookUpConstraintName == null ? num : objLookUpConstraintName);
                                sb.append("\"\n");
                            }
                        } else if (type == Float.TYPE) {
                            Float f = (Float) obj;
                            if (f.floatValue() != -1.0f) {
                                sb.append("    ");
                                sb.append(name);
                                sb.append(" = \"");
                                sb.append(f);
                                sb.append("\"\n");
                            }
                        }
                    } catch (IllegalAccessException e) {
                        Log.e("ConstraintSet", "Error accessing ConstraintSet field", e);
                    }
                }
            }
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Motion {
        public static final SparseIntArray a;
        public boolean mApply = false;
        public int mAnimateRelativeTo = -1;
        public int mAnimateCircleAngleTo = 0;
        public String mTransitionEasing = null;
        public int mPathMotionArc = -1;
        public int mDrawPath = 0;
        public float mMotionStagger = Float.NaN;
        public int mPolarRelativeTo = -1;
        public float mPathRotate = Float.NaN;
        public float mQuantizeMotionPhase = Float.NaN;
        public int mQuantizeMotionSteps = -1;
        public String mQuantizeInterpolatorString = null;
        public int mQuantizeInterpolatorType = -3;
        public int mQuantizeInterpolatorID = -1;

        static {
            SparseIntArray sparseIntArray = new SparseIntArray();
            a = sparseIntArray;
            sparseIntArray.append(gi1.Motion_motionPathRotate, 1);
            sparseIntArray.append(gi1.Motion_pathMotionArc, 2);
            sparseIntArray.append(gi1.Motion_transitionEasing, 3);
            sparseIntArray.append(gi1.Motion_drawPath, 4);
            sparseIntArray.append(gi1.Motion_animateRelativeTo, 5);
            sparseIntArray.append(gi1.Motion_animateCircleAngleTo, 6);
            sparseIntArray.append(gi1.Motion_motionStagger, 7);
            sparseIntArray.append(gi1.Motion_quantizeMotionSteps, 8);
            sparseIntArray.append(gi1.Motion_quantizeMotionPhase, 9);
            sparseIntArray.append(gi1.Motion_quantizeMotionInterpolator, 10);
        }

        public final void a(Context context, AttributeSet attributeSet) {
            TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, gi1.Motion);
            this.mApply = true;
            int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
            for (int i = 0; i < indexCount; i++) {
                int index = typedArrayObtainStyledAttributes.getIndex(i);
                switch (a.get(index)) {
                    case 1:
                        this.mPathRotate = typedArrayObtainStyledAttributes.getFloat(index, this.mPathRotate);
                        break;
                    case 2:
                        this.mPathMotionArc = typedArrayObtainStyledAttributes.getInt(index, this.mPathMotionArc);
                        break;
                    case 3:
                        if (typedArrayObtainStyledAttributes.peekValue(index).type == 3) {
                            this.mTransitionEasing = typedArrayObtainStyledAttributes.getString(index);
                        } else {
                            this.mTransitionEasing = Easing.NAMED_EASING[typedArrayObtainStyledAttributes.getInteger(index, 0)];
                        }
                        break;
                    case 4:
                        this.mDrawPath = typedArrayObtainStyledAttributes.getInt(index, 0);
                        break;
                    case 5:
                        this.mAnimateRelativeTo = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.mAnimateRelativeTo);
                        break;
                    case 6:
                        this.mAnimateCircleAngleTo = typedArrayObtainStyledAttributes.getInteger(index, this.mAnimateCircleAngleTo);
                        break;
                    case 7:
                        this.mMotionStagger = typedArrayObtainStyledAttributes.getFloat(index, this.mMotionStagger);
                        break;
                    case 8:
                        this.mQuantizeMotionSteps = typedArrayObtainStyledAttributes.getInteger(index, this.mQuantizeMotionSteps);
                        break;
                    case 9:
                        this.mQuantizeMotionPhase = typedArrayObtainStyledAttributes.getFloat(index, this.mQuantizeMotionPhase);
                        break;
                    case 10:
                        int i2 = typedArrayObtainStyledAttributes.peekValue(index).type;
                        if (i2 == 1) {
                            int resourceId = typedArrayObtainStyledAttributes.getResourceId(index, -1);
                            this.mQuantizeInterpolatorID = resourceId;
                            if (resourceId != -1) {
                                this.mQuantizeInterpolatorType = -2;
                            }
                        } else if (i2 == 3) {
                            String string = typedArrayObtainStyledAttributes.getString(index);
                            this.mQuantizeInterpolatorString = string;
                            if (string.indexOf("/") > 0) {
                                this.mQuantizeInterpolatorID = typedArrayObtainStyledAttributes.getResourceId(index, -1);
                                this.mQuantizeInterpolatorType = -2;
                            } else {
                                this.mQuantizeInterpolatorType = -1;
                            }
                        } else {
                            this.mQuantizeInterpolatorType = typedArrayObtainStyledAttributes.getInteger(index, this.mQuantizeInterpolatorID);
                        }
                        break;
                }
            }
            typedArrayObtainStyledAttributes.recycle();
        }

        public void copyFrom(Motion motion) {
            this.mApply = motion.mApply;
            this.mAnimateRelativeTo = motion.mAnimateRelativeTo;
            this.mTransitionEasing = motion.mTransitionEasing;
            this.mPathMotionArc = motion.mPathMotionArc;
            this.mDrawPath = motion.mDrawPath;
            this.mPathRotate = motion.mPathRotate;
            this.mMotionStagger = motion.mMotionStagger;
            this.mPolarRelativeTo = motion.mPolarRelativeTo;
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class PropertySet {
        public boolean mApply = false;
        public int visibility = 0;
        public int mVisibilityMode = 0;
        public float alpha = 1.0f;
        public float mProgress = Float.NaN;

        public final void a(Context context, AttributeSet attributeSet) {
            TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, gi1.PropertySet);
            this.mApply = true;
            int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
            for (int i = 0; i < indexCount; i++) {
                int index = typedArrayObtainStyledAttributes.getIndex(i);
                if (index == gi1.PropertySet_android_alpha) {
                    this.alpha = typedArrayObtainStyledAttributes.getFloat(index, this.alpha);
                } else if (index == gi1.PropertySet_android_visibility) {
                    int i2 = typedArrayObtainStyledAttributes.getInt(index, this.visibility);
                    this.visibility = i2;
                    this.visibility = ConstraintSet.f[i2];
                } else if (index == gi1.PropertySet_visibilityMode) {
                    this.mVisibilityMode = typedArrayObtainStyledAttributes.getInt(index, this.mVisibilityMode);
                } else if (index == gi1.PropertySet_motionProgress) {
                    this.mProgress = typedArrayObtainStyledAttributes.getFloat(index, this.mProgress);
                }
            }
            typedArrayObtainStyledAttributes.recycle();
        }

        public void copyFrom(PropertySet propertySet) {
            this.mApply = propertySet.mApply;
            this.visibility = propertySet.visibility;
            this.alpha = propertySet.alpha;
            this.mProgress = propertySet.mProgress;
            this.mVisibilityMode = propertySet.mVisibilityMode;
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Transform {
        public static final SparseIntArray a;
        public boolean mApply = false;
        public float rotation = qf.HUE_RED;
        public float rotationX = qf.HUE_RED;
        public float rotationY = qf.HUE_RED;
        public float scaleX = 1.0f;
        public float scaleY = 1.0f;
        public float transformPivotX = Float.NaN;
        public float transformPivotY = Float.NaN;
        public int transformPivotTarget = -1;
        public float translationX = qf.HUE_RED;
        public float translationY = qf.HUE_RED;
        public float translationZ = qf.HUE_RED;
        public boolean applyElevation = false;
        public float elevation = qf.HUE_RED;

        static {
            SparseIntArray sparseIntArray = new SparseIntArray();
            a = sparseIntArray;
            sparseIntArray.append(gi1.Transform_android_rotation, 1);
            sparseIntArray.append(gi1.Transform_android_rotationX, 2);
            sparseIntArray.append(gi1.Transform_android_rotationY, 3);
            sparseIntArray.append(gi1.Transform_android_scaleX, 4);
            sparseIntArray.append(gi1.Transform_android_scaleY, 5);
            sparseIntArray.append(gi1.Transform_android_transformPivotX, 6);
            sparseIntArray.append(gi1.Transform_android_transformPivotY, 7);
            sparseIntArray.append(gi1.Transform_android_translationX, 8);
            sparseIntArray.append(gi1.Transform_android_translationY, 9);
            sparseIntArray.append(gi1.Transform_android_translationZ, 10);
            sparseIntArray.append(gi1.Transform_android_elevation, 11);
            sparseIntArray.append(gi1.Transform_transformPivotTarget, 12);
        }

        public final void a(Context context, AttributeSet attributeSet) {
            TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, gi1.Transform);
            this.mApply = true;
            int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
            for (int i = 0; i < indexCount; i++) {
                int index = typedArrayObtainStyledAttributes.getIndex(i);
                switch (a.get(index)) {
                    case 1:
                        this.rotation = typedArrayObtainStyledAttributes.getFloat(index, this.rotation);
                        break;
                    case 2:
                        this.rotationX = typedArrayObtainStyledAttributes.getFloat(index, this.rotationX);
                        break;
                    case 3:
                        this.rotationY = typedArrayObtainStyledAttributes.getFloat(index, this.rotationY);
                        break;
                    case 4:
                        this.scaleX = typedArrayObtainStyledAttributes.getFloat(index, this.scaleX);
                        break;
                    case 5:
                        this.scaleY = typedArrayObtainStyledAttributes.getFloat(index, this.scaleY);
                        break;
                    case 6:
                        this.transformPivotX = typedArrayObtainStyledAttributes.getDimension(index, this.transformPivotX);
                        break;
                    case 7:
                        this.transformPivotY = typedArrayObtainStyledAttributes.getDimension(index, this.transformPivotY);
                        break;
                    case 8:
                        this.translationX = typedArrayObtainStyledAttributes.getDimension(index, this.translationX);
                        break;
                    case 9:
                        this.translationY = typedArrayObtainStyledAttributes.getDimension(index, this.translationY);
                        break;
                    case 10:
                        this.translationZ = typedArrayObtainStyledAttributes.getDimension(index, this.translationZ);
                        break;
                    case 11:
                        this.applyElevation = true;
                        this.elevation = typedArrayObtainStyledAttributes.getDimension(index, this.elevation);
                        break;
                    case 12:
                        this.transformPivotTarget = ConstraintSet.f(typedArrayObtainStyledAttributes, index, this.transformPivotTarget);
                        break;
                }
            }
            typedArrayObtainStyledAttributes.recycle();
        }

        public void copyFrom(Transform transform) {
            this.mApply = transform.mApply;
            this.rotation = transform.rotation;
            this.rotationX = transform.rotationX;
            this.rotationY = transform.rotationY;
            this.scaleX = transform.scaleX;
            this.scaleY = transform.scaleY;
            this.transformPivotX = transform.transformPivotX;
            this.transformPivotY = transform.transformPivotY;
            this.transformPivotTarget = transform.transformPivotTarget;
            this.translationX = transform.translationX;
            this.translationY = transform.translationY;
            this.translationZ = transform.translationZ;
            this.applyElevation = transform.applyElevation;
            this.elevation = transform.elevation;
        }
    }

    static {
        SparseIntArray sparseIntArray = new SparseIntArray();
        g = sparseIntArray;
        SparseIntArray sparseIntArray2 = new SparseIntArray();
        h = sparseIntArray2;
        sparseIntArray.append(gi1.Constraint_layout_constraintLeft_toLeftOf, 25);
        sparseIntArray.append(gi1.Constraint_layout_constraintLeft_toRightOf, 26);
        sparseIntArray.append(gi1.Constraint_layout_constraintRight_toLeftOf, 29);
        sparseIntArray.append(gi1.Constraint_layout_constraintRight_toRightOf, 30);
        sparseIntArray.append(gi1.Constraint_layout_constraintTop_toTopOf, 36);
        sparseIntArray.append(gi1.Constraint_layout_constraintTop_toBottomOf, 35);
        sparseIntArray.append(gi1.Constraint_layout_constraintBottom_toTopOf, 4);
        sparseIntArray.append(gi1.Constraint_layout_constraintBottom_toBottomOf, 3);
        sparseIntArray.append(gi1.Constraint_layout_constraintBaseline_toBaselineOf, 1);
        sparseIntArray.append(gi1.Constraint_layout_constraintBaseline_toTopOf, 91);
        sparseIntArray.append(gi1.Constraint_layout_constraintBaseline_toBottomOf, 92);
        sparseIntArray.append(gi1.Constraint_layout_editor_absoluteX, 6);
        sparseIntArray.append(gi1.Constraint_layout_editor_absoluteY, 7);
        sparseIntArray.append(gi1.Constraint_layout_constraintGuide_begin, 17);
        sparseIntArray.append(gi1.Constraint_layout_constraintGuide_end, 18);
        sparseIntArray.append(gi1.Constraint_layout_constraintGuide_percent, 19);
        sparseIntArray.append(gi1.Constraint_guidelineUseRtl, 99);
        sparseIntArray.append(gi1.Constraint_android_orientation, 27);
        sparseIntArray.append(gi1.Constraint_layout_constraintStart_toEndOf, 32);
        sparseIntArray.append(gi1.Constraint_layout_constraintStart_toStartOf, 33);
        sparseIntArray.append(gi1.Constraint_layout_constraintEnd_toStartOf, 10);
        sparseIntArray.append(gi1.Constraint_layout_constraintEnd_toEndOf, 9);
        sparseIntArray.append(gi1.Constraint_layout_goneMarginLeft, 13);
        sparseIntArray.append(gi1.Constraint_layout_goneMarginTop, 16);
        sparseIntArray.append(gi1.Constraint_layout_goneMarginRight, 14);
        sparseIntArray.append(gi1.Constraint_layout_goneMarginBottom, 11);
        sparseIntArray.append(gi1.Constraint_layout_goneMarginStart, 15);
        sparseIntArray.append(gi1.Constraint_layout_goneMarginEnd, 12);
        sparseIntArray.append(gi1.Constraint_layout_constraintVertical_weight, 40);
        sparseIntArray.append(gi1.Constraint_layout_constraintHorizontal_weight, 39);
        sparseIntArray.append(gi1.Constraint_layout_constraintHorizontal_chainStyle, 41);
        sparseIntArray.append(gi1.Constraint_layout_constraintVertical_chainStyle, 42);
        sparseIntArray.append(gi1.Constraint_layout_constraintHorizontal_bias, 20);
        sparseIntArray.append(gi1.Constraint_layout_constraintVertical_bias, 37);
        sparseIntArray.append(gi1.Constraint_layout_constraintDimensionRatio, 5);
        sparseIntArray.append(gi1.Constraint_layout_constraintLeft_creator, 87);
        sparseIntArray.append(gi1.Constraint_layout_constraintTop_creator, 87);
        sparseIntArray.append(gi1.Constraint_layout_constraintRight_creator, 87);
        sparseIntArray.append(gi1.Constraint_layout_constraintBottom_creator, 87);
        sparseIntArray.append(gi1.Constraint_layout_constraintBaseline_creator, 87);
        sparseIntArray.append(gi1.Constraint_android_layout_marginLeft, 24);
        sparseIntArray.append(gi1.Constraint_android_layout_marginRight, 28);
        sparseIntArray.append(gi1.Constraint_android_layout_marginStart, 31);
        sparseIntArray.append(gi1.Constraint_android_layout_marginEnd, 8);
        sparseIntArray.append(gi1.Constraint_android_layout_marginTop, 34);
        sparseIntArray.append(gi1.Constraint_android_layout_marginBottom, 2);
        sparseIntArray.append(gi1.Constraint_android_layout_width, 23);
        sparseIntArray.append(gi1.Constraint_android_layout_height, 21);
        sparseIntArray.append(gi1.Constraint_layout_constraintWidth, 95);
        sparseIntArray.append(gi1.Constraint_layout_constraintHeight, 96);
        sparseIntArray.append(gi1.Constraint_android_visibility, 22);
        sparseIntArray.append(gi1.Constraint_android_alpha, 43);
        sparseIntArray.append(gi1.Constraint_android_elevation, 44);
        sparseIntArray.append(gi1.Constraint_android_rotationX, 45);
        sparseIntArray.append(gi1.Constraint_android_rotationY, 46);
        sparseIntArray.append(gi1.Constraint_android_rotation, 60);
        sparseIntArray.append(gi1.Constraint_android_scaleX, 47);
        sparseIntArray.append(gi1.Constraint_android_scaleY, 48);
        sparseIntArray.append(gi1.Constraint_android_transformPivotX, 49);
        sparseIntArray.append(gi1.Constraint_android_transformPivotY, 50);
        sparseIntArray.append(gi1.Constraint_android_translationX, 51);
        sparseIntArray.append(gi1.Constraint_android_translationY, 52);
        sparseIntArray.append(gi1.Constraint_android_translationZ, 53);
        sparseIntArray.append(gi1.Constraint_layout_constraintWidth_default, 54);
        sparseIntArray.append(gi1.Constraint_layout_constraintHeight_default, 55);
        sparseIntArray.append(gi1.Constraint_layout_constraintWidth_max, 56);
        sparseIntArray.append(gi1.Constraint_layout_constraintHeight_max, 57);
        sparseIntArray.append(gi1.Constraint_layout_constraintWidth_min, 58);
        sparseIntArray.append(gi1.Constraint_layout_constraintHeight_min, 59);
        sparseIntArray.append(gi1.Constraint_layout_constraintCircle, 61);
        sparseIntArray.append(gi1.Constraint_layout_constraintCircleRadius, 62);
        sparseIntArray.append(gi1.Constraint_layout_constraintCircleAngle, 63);
        sparseIntArray.append(gi1.Constraint_animateRelativeTo, 64);
        sparseIntArray.append(gi1.Constraint_transitionEasing, 65);
        sparseIntArray.append(gi1.Constraint_drawPath, 66);
        sparseIntArray.append(gi1.Constraint_transitionPathRotate, 67);
        sparseIntArray.append(gi1.Constraint_motionStagger, 79);
        sparseIntArray.append(gi1.Constraint_android_id, 38);
        sparseIntArray.append(gi1.Constraint_motionProgress, 68);
        sparseIntArray.append(gi1.Constraint_layout_constraintWidth_percent, 69);
        sparseIntArray.append(gi1.Constraint_layout_constraintHeight_percent, 70);
        sparseIntArray.append(gi1.Constraint_layout_wrapBehaviorInParent, 97);
        sparseIntArray.append(gi1.Constraint_chainUseRtl, 71);
        sparseIntArray.append(gi1.Constraint_barrierDirection, 72);
        sparseIntArray.append(gi1.Constraint_barrierMargin, 73);
        sparseIntArray.append(gi1.Constraint_constraint_referenced_ids, 74);
        sparseIntArray.append(gi1.Constraint_barrierAllowsGoneWidgets, 75);
        sparseIntArray.append(gi1.Constraint_pathMotionArc, 76);
        sparseIntArray.append(gi1.Constraint_layout_constraintTag, 77);
        sparseIntArray.append(gi1.Constraint_visibilityMode, 78);
        sparseIntArray.append(gi1.Constraint_layout_constrainedWidth, 80);
        sparseIntArray.append(gi1.Constraint_layout_constrainedHeight, 81);
        sparseIntArray.append(gi1.Constraint_polarRelativeTo, 82);
        sparseIntArray.append(gi1.Constraint_transformPivotTarget, 83);
        sparseIntArray.append(gi1.Constraint_quantizeMotionSteps, 84);
        sparseIntArray.append(gi1.Constraint_quantizeMotionPhase, 85);
        sparseIntArray.append(gi1.Constraint_quantizeMotionInterpolator, 86);
        int i = gi1.ConstraintOverride_layout_editor_absoluteY;
        sparseIntArray2.append(i, 6);
        sparseIntArray2.append(i, 7);
        sparseIntArray2.append(gi1.ConstraintOverride_android_orientation, 27);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_goneMarginLeft, 13);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_goneMarginTop, 16);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_goneMarginRight, 14);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_goneMarginBottom, 11);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_goneMarginStart, 15);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_goneMarginEnd, 12);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintVertical_weight, 40);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintHorizontal_weight, 39);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintHorizontal_chainStyle, 41);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintVertical_chainStyle, 42);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintHorizontal_bias, 20);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintVertical_bias, 37);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintDimensionRatio, 5);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintLeft_creator, 87);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintTop_creator, 87);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintRight_creator, 87);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintBottom_creator, 87);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintBaseline_creator, 87);
        sparseIntArray2.append(gi1.ConstraintOverride_android_layout_marginLeft, 24);
        sparseIntArray2.append(gi1.ConstraintOverride_android_layout_marginRight, 28);
        sparseIntArray2.append(gi1.ConstraintOverride_android_layout_marginStart, 31);
        sparseIntArray2.append(gi1.ConstraintOverride_android_layout_marginEnd, 8);
        sparseIntArray2.append(gi1.ConstraintOverride_android_layout_marginTop, 34);
        sparseIntArray2.append(gi1.ConstraintOverride_android_layout_marginBottom, 2);
        sparseIntArray2.append(gi1.ConstraintOverride_android_layout_width, 23);
        sparseIntArray2.append(gi1.ConstraintOverride_android_layout_height, 21);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintWidth, 95);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintHeight, 96);
        sparseIntArray2.append(gi1.ConstraintOverride_android_visibility, 22);
        sparseIntArray2.append(gi1.ConstraintOverride_android_alpha, 43);
        sparseIntArray2.append(gi1.ConstraintOverride_android_elevation, 44);
        sparseIntArray2.append(gi1.ConstraintOverride_android_rotationX, 45);
        sparseIntArray2.append(gi1.ConstraintOverride_android_rotationY, 46);
        sparseIntArray2.append(gi1.ConstraintOverride_android_rotation, 60);
        sparseIntArray2.append(gi1.ConstraintOverride_android_scaleX, 47);
        sparseIntArray2.append(gi1.ConstraintOverride_android_scaleY, 48);
        sparseIntArray2.append(gi1.ConstraintOverride_android_transformPivotX, 49);
        sparseIntArray2.append(gi1.ConstraintOverride_android_transformPivotY, 50);
        sparseIntArray2.append(gi1.ConstraintOverride_android_translationX, 51);
        sparseIntArray2.append(gi1.ConstraintOverride_android_translationY, 52);
        sparseIntArray2.append(gi1.ConstraintOverride_android_translationZ, 53);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintWidth_default, 54);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintHeight_default, 55);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintWidth_max, 56);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintHeight_max, 57);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintWidth_min, 58);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintHeight_min, 59);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintCircleRadius, 62);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintCircleAngle, 63);
        sparseIntArray2.append(gi1.ConstraintOverride_animateRelativeTo, 64);
        sparseIntArray2.append(gi1.ConstraintOverride_transitionEasing, 65);
        sparseIntArray2.append(gi1.ConstraintOverride_drawPath, 66);
        sparseIntArray2.append(gi1.ConstraintOverride_transitionPathRotate, 67);
        sparseIntArray2.append(gi1.ConstraintOverride_motionStagger, 79);
        sparseIntArray2.append(gi1.ConstraintOverride_android_id, 38);
        sparseIntArray2.append(gi1.ConstraintOverride_motionTarget, 98);
        sparseIntArray2.append(gi1.ConstraintOverride_motionProgress, 68);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintWidth_percent, 69);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintHeight_percent, 70);
        sparseIntArray2.append(gi1.ConstraintOverride_chainUseRtl, 71);
        sparseIntArray2.append(gi1.ConstraintOverride_barrierDirection, 72);
        sparseIntArray2.append(gi1.ConstraintOverride_barrierMargin, 73);
        sparseIntArray2.append(gi1.ConstraintOverride_constraint_referenced_ids, 74);
        sparseIntArray2.append(gi1.ConstraintOverride_barrierAllowsGoneWidgets, 75);
        sparseIntArray2.append(gi1.ConstraintOverride_pathMotionArc, 76);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constraintTag, 77);
        sparseIntArray2.append(gi1.ConstraintOverride_visibilityMode, 78);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constrainedWidth, 80);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_constrainedHeight, 81);
        sparseIntArray2.append(gi1.ConstraintOverride_polarRelativeTo, 82);
        sparseIntArray2.append(gi1.ConstraintOverride_transformPivotTarget, 83);
        sparseIntArray2.append(gi1.ConstraintOverride_quantizeMotionSteps, 84);
        sparseIntArray2.append(gi1.ConstraintOverride_quantizeMotionPhase, 85);
        sparseIntArray2.append(gi1.ConstraintOverride_quantizeMotionInterpolator, 86);
        sparseIntArray2.append(gi1.ConstraintOverride_layout_wrapBehaviorInParent, 97);
    }

    public static Constraint buildDelta(Context context, XmlPullParser xmlPullParser) {
        AttributeSet attributeSetAsAttributeSet = Xml.asAttributeSet(xmlPullParser);
        Constraint constraint = new Constraint();
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSetAsAttributeSet, gi1.ConstraintOverride);
        i(constraint, typedArrayObtainStyledAttributes);
        typedArrayObtainStyledAttributes.recycle();
        return constraint;
    }

    public static int[] c(Barrier barrier, String str) {
        int iIntValue;
        Object designInformation;
        String[] strArrSplit = str.split(",");
        Context context = barrier.getContext();
        int[] iArr = new int[strArrSplit.length];
        int i = 0;
        int i2 = 0;
        while (i < strArrSplit.length) {
            String strTrim = strArrSplit[i].trim();
            try {
                iIntValue = sg1.class.getField(strTrim).getInt(null);
            } catch (Exception unused) {
                iIntValue = 0;
            }
            if (iIntValue == 0) {
                iIntValue = context.getResources().getIdentifier(strTrim, "id", context.getPackageName());
            }
            if (iIntValue == 0 && barrier.isInEditMode() && (barrier.getParent() instanceof ConstraintLayout) && (designInformation = ((ConstraintLayout) barrier.getParent()).getDesignInformation(0, strTrim)) != null && (designInformation instanceof Integer)) {
                iIntValue = ((Integer) designInformation).intValue();
            }
            iArr[i2] = iIntValue;
            i++;
            i2++;
        }
        return i2 != strArrSplit.length ? Arrays.copyOf(iArr, i2) : iArr;
    }

    private void createHorizontalChain(int i, int i2, int i3, int i4, int[] iArr, float[] fArr, int i5, int i6, int i7) {
        if (iArr.length < 2) {
            jj1.h("must have 2 or more widgets in a chain");
            return;
        }
        if (fArr != null && fArr.length != iArr.length) {
            jj1.h("must have 2 or more widgets in a chain");
            return;
        }
        if (fArr != null) {
            e(iArr[0]).layout.horizontalWeight = fArr[0];
        }
        e(iArr[0]).layout.horizontalChainStyle = i5;
        connect(iArr[0], i6, i, i2, -1);
        for (int i8 = 1; i8 < iArr.length; i8++) {
            int i9 = i8 - 1;
            connect(iArr[i8], i6, iArr[i9], i7, -1);
            connect(iArr[i9], i7, iArr[i8], i6, -1);
            if (fArr != null) {
                e(iArr[i8]).layout.horizontalWeight = fArr[i8];
            }
        }
        connect(iArr[iArr.length - 1], i7, i3, i4, -1);
    }

    public static Constraint d(Context context, AttributeSet attributeSet, boolean z) {
        Constraint constraint = new Constraint();
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, z ? gi1.ConstraintOverride : gi1.Constraint);
        if (z) {
            i(constraint, typedArrayObtainStyledAttributes);
        } else {
            int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
            for (int i = 0; i < indexCount; i++) {
                int index = typedArrayObtainStyledAttributes.getIndex(i);
                if (index != gi1.Constraint_android_id && gi1.Constraint_android_layout_marginStart != index && gi1.Constraint_android_layout_marginEnd != index) {
                    constraint.motion.mApply = true;
                    constraint.layout.mApply = true;
                    constraint.propertySet.mApply = true;
                    constraint.transform.mApply = true;
                }
                SparseIntArray sparseIntArray = g;
                switch (sparseIntArray.get(index)) {
                    case 1:
                        Layout layout = constraint.layout;
                        layout.baselineToBaseline = f(typedArrayObtainStyledAttributes, index, layout.baselineToBaseline);
                        break;
                    case 2:
                        Layout layout2 = constraint.layout;
                        layout2.bottomMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout2.bottomMargin);
                        break;
                    case 3:
                        Layout layout3 = constraint.layout;
                        layout3.bottomToBottom = f(typedArrayObtainStyledAttributes, index, layout3.bottomToBottom);
                        break;
                    case 4:
                        Layout layout4 = constraint.layout;
                        layout4.bottomToTop = f(typedArrayObtainStyledAttributes, index, layout4.bottomToTop);
                        break;
                    case 5:
                        constraint.layout.dimensionRatio = typedArrayObtainStyledAttributes.getString(index);
                        break;
                    case 6:
                        Layout layout5 = constraint.layout;
                        layout5.editorAbsoluteX = typedArrayObtainStyledAttributes.getDimensionPixelOffset(index, layout5.editorAbsoluteX);
                        break;
                    case 7:
                        Layout layout6 = constraint.layout;
                        layout6.editorAbsoluteY = typedArrayObtainStyledAttributes.getDimensionPixelOffset(index, layout6.editorAbsoluteY);
                        break;
                    case 8:
                        Layout layout7 = constraint.layout;
                        layout7.endMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout7.endMargin);
                        break;
                    case 9:
                        Layout layout8 = constraint.layout;
                        layout8.endToEnd = f(typedArrayObtainStyledAttributes, index, layout8.endToEnd);
                        break;
                    case 10:
                        Layout layout9 = constraint.layout;
                        layout9.endToStart = f(typedArrayObtainStyledAttributes, index, layout9.endToStart);
                        break;
                    case 11:
                        Layout layout10 = constraint.layout;
                        layout10.goneBottomMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout10.goneBottomMargin);
                        break;
                    case 12:
                        Layout layout11 = constraint.layout;
                        layout11.goneEndMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout11.goneEndMargin);
                        break;
                    case 13:
                        Layout layout12 = constraint.layout;
                        layout12.goneLeftMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout12.goneLeftMargin);
                        break;
                    case 14:
                        Layout layout13 = constraint.layout;
                        layout13.goneRightMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout13.goneRightMargin);
                        break;
                    case 15:
                        Layout layout14 = constraint.layout;
                        layout14.goneStartMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout14.goneStartMargin);
                        break;
                    case 16:
                        Layout layout15 = constraint.layout;
                        layout15.goneTopMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout15.goneTopMargin);
                        break;
                    case 17:
                        Layout layout16 = constraint.layout;
                        layout16.guideBegin = typedArrayObtainStyledAttributes.getDimensionPixelOffset(index, layout16.guideBegin);
                        break;
                    case 18:
                        Layout layout17 = constraint.layout;
                        layout17.guideEnd = typedArrayObtainStyledAttributes.getDimensionPixelOffset(index, layout17.guideEnd);
                        break;
                    case 19:
                        Layout layout18 = constraint.layout;
                        layout18.guidePercent = typedArrayObtainStyledAttributes.getFloat(index, layout18.guidePercent);
                        break;
                    case 20:
                        Layout layout19 = constraint.layout;
                        layout19.horizontalBias = typedArrayObtainStyledAttributes.getFloat(index, layout19.horizontalBias);
                        break;
                    case 21:
                        Layout layout20 = constraint.layout;
                        layout20.mHeight = typedArrayObtainStyledAttributes.getLayoutDimension(index, layout20.mHeight);
                        break;
                    case 22:
                        PropertySet propertySet = constraint.propertySet;
                        propertySet.visibility = typedArrayObtainStyledAttributes.getInt(index, propertySet.visibility);
                        PropertySet propertySet2 = constraint.propertySet;
                        propertySet2.visibility = f[propertySet2.visibility];
                        break;
                    case 23:
                        Layout layout21 = constraint.layout;
                        layout21.mWidth = typedArrayObtainStyledAttributes.getLayoutDimension(index, layout21.mWidth);
                        break;
                    case 24:
                        Layout layout22 = constraint.layout;
                        layout22.leftMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout22.leftMargin);
                        break;
                    case 25:
                        Layout layout23 = constraint.layout;
                        layout23.leftToLeft = f(typedArrayObtainStyledAttributes, index, layout23.leftToLeft);
                        break;
                    case 26:
                        Layout layout24 = constraint.layout;
                        layout24.leftToRight = f(typedArrayObtainStyledAttributes, index, layout24.leftToRight);
                        break;
                    case 27:
                        Layout layout25 = constraint.layout;
                        layout25.orientation = typedArrayObtainStyledAttributes.getInt(index, layout25.orientation);
                        break;
                    case 28:
                        Layout layout26 = constraint.layout;
                        layout26.rightMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout26.rightMargin);
                        break;
                    case 29:
                        Layout layout27 = constraint.layout;
                        layout27.rightToLeft = f(typedArrayObtainStyledAttributes, index, layout27.rightToLeft);
                        break;
                    case 30:
                        Layout layout28 = constraint.layout;
                        layout28.rightToRight = f(typedArrayObtainStyledAttributes, index, layout28.rightToRight);
                        break;
                    case 31:
                        Layout layout29 = constraint.layout;
                        layout29.startMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout29.startMargin);
                        break;
                    case 32:
                        Layout layout30 = constraint.layout;
                        layout30.startToEnd = f(typedArrayObtainStyledAttributes, index, layout30.startToEnd);
                        break;
                    case 33:
                        Layout layout31 = constraint.layout;
                        layout31.startToStart = f(typedArrayObtainStyledAttributes, index, layout31.startToStart);
                        break;
                    case 34:
                        Layout layout32 = constraint.layout;
                        layout32.topMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout32.topMargin);
                        break;
                    case 35:
                        Layout layout33 = constraint.layout;
                        layout33.topToBottom = f(typedArrayObtainStyledAttributes, index, layout33.topToBottom);
                        break;
                    case 36:
                        Layout layout34 = constraint.layout;
                        layout34.topToTop = f(typedArrayObtainStyledAttributes, index, layout34.topToTop);
                        break;
                    case 37:
                        Layout layout35 = constraint.layout;
                        layout35.verticalBias = typedArrayObtainStyledAttributes.getFloat(index, layout35.verticalBias);
                        break;
                    case 38:
                        constraint.a = typedArrayObtainStyledAttributes.getResourceId(index, constraint.a);
                        break;
                    case 39:
                        Layout layout36 = constraint.layout;
                        layout36.horizontalWeight = typedArrayObtainStyledAttributes.getFloat(index, layout36.horizontalWeight);
                        break;
                    case 40:
                        Layout layout37 = constraint.layout;
                        layout37.verticalWeight = typedArrayObtainStyledAttributes.getFloat(index, layout37.verticalWeight);
                        break;
                    case 41:
                        Layout layout38 = constraint.layout;
                        layout38.horizontalChainStyle = typedArrayObtainStyledAttributes.getInt(index, layout38.horizontalChainStyle);
                        break;
                    case 42:
                        Layout layout39 = constraint.layout;
                        layout39.verticalChainStyle = typedArrayObtainStyledAttributes.getInt(index, layout39.verticalChainStyle);
                        break;
                    case 43:
                        PropertySet propertySet3 = constraint.propertySet;
                        propertySet3.alpha = typedArrayObtainStyledAttributes.getFloat(index, propertySet3.alpha);
                        break;
                    case 44:
                        Transform transform = constraint.transform;
                        transform.applyElevation = true;
                        transform.elevation = typedArrayObtainStyledAttributes.getDimension(index, transform.elevation);
                        break;
                    case 45:
                        Transform transform2 = constraint.transform;
                        transform2.rotationX = typedArrayObtainStyledAttributes.getFloat(index, transform2.rotationX);
                        break;
                    case 46:
                        Transform transform3 = constraint.transform;
                        transform3.rotationY = typedArrayObtainStyledAttributes.getFloat(index, transform3.rotationY);
                        break;
                    case 47:
                        Transform transform4 = constraint.transform;
                        transform4.scaleX = typedArrayObtainStyledAttributes.getFloat(index, transform4.scaleX);
                        break;
                    case 48:
                        Transform transform5 = constraint.transform;
                        transform5.scaleY = typedArrayObtainStyledAttributes.getFloat(index, transform5.scaleY);
                        break;
                    case 49:
                        Transform transform6 = constraint.transform;
                        transform6.transformPivotX = typedArrayObtainStyledAttributes.getDimension(index, transform6.transformPivotX);
                        break;
                    case 50:
                        Transform transform7 = constraint.transform;
                        transform7.transformPivotY = typedArrayObtainStyledAttributes.getDimension(index, transform7.transformPivotY);
                        break;
                    case 51:
                        Transform transform8 = constraint.transform;
                        transform8.translationX = typedArrayObtainStyledAttributes.getDimension(index, transform8.translationX);
                        break;
                    case 52:
                        Transform transform9 = constraint.transform;
                        transform9.translationY = typedArrayObtainStyledAttributes.getDimension(index, transform9.translationY);
                        break;
                    case 53:
                        Transform transform10 = constraint.transform;
                        transform10.translationZ = typedArrayObtainStyledAttributes.getDimension(index, transform10.translationZ);
                        break;
                    case 54:
                        Layout layout40 = constraint.layout;
                        layout40.widthDefault = typedArrayObtainStyledAttributes.getInt(index, layout40.widthDefault);
                        break;
                    case 55:
                        Layout layout41 = constraint.layout;
                        layout41.heightDefault = typedArrayObtainStyledAttributes.getInt(index, layout41.heightDefault);
                        break;
                    case 56:
                        Layout layout42 = constraint.layout;
                        layout42.widthMax = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout42.widthMax);
                        break;
                    case 57:
                        Layout layout43 = constraint.layout;
                        layout43.heightMax = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout43.heightMax);
                        break;
                    case 58:
                        Layout layout44 = constraint.layout;
                        layout44.widthMin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout44.widthMin);
                        break;
                    case 59:
                        Layout layout45 = constraint.layout;
                        layout45.heightMin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout45.heightMin);
                        break;
                    case 60:
                        Transform transform11 = constraint.transform;
                        transform11.rotation = typedArrayObtainStyledAttributes.getFloat(index, transform11.rotation);
                        break;
                    case 61:
                        Layout layout46 = constraint.layout;
                        layout46.circleConstraint = f(typedArrayObtainStyledAttributes, index, layout46.circleConstraint);
                        break;
                    case 62:
                        Layout layout47 = constraint.layout;
                        layout47.circleRadius = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout47.circleRadius);
                        break;
                    case 63:
                        Layout layout48 = constraint.layout;
                        layout48.circleAngle = typedArrayObtainStyledAttributes.getFloat(index, layout48.circleAngle);
                        break;
                    case 64:
                        Motion motion = constraint.motion;
                        motion.mAnimateRelativeTo = f(typedArrayObtainStyledAttributes, index, motion.mAnimateRelativeTo);
                        break;
                    case 65:
                        int i2 = typedArrayObtainStyledAttributes.peekValue(index).type;
                        Motion motion2 = constraint.motion;
                        if (i2 == 3) {
                            motion2.mTransitionEasing = typedArrayObtainStyledAttributes.getString(index);
                        } else {
                            motion2.mTransitionEasing = Easing.NAMED_EASING[typedArrayObtainStyledAttributes.getInteger(index, 0)];
                        }
                        break;
                    case 66:
                        constraint.motion.mDrawPath = typedArrayObtainStyledAttributes.getInt(index, 0);
                        break;
                    case 67:
                        Motion motion3 = constraint.motion;
                        motion3.mPathRotate = typedArrayObtainStyledAttributes.getFloat(index, motion3.mPathRotate);
                        break;
                    case 68:
                        PropertySet propertySet4 = constraint.propertySet;
                        propertySet4.mProgress = typedArrayObtainStyledAttributes.getFloat(index, propertySet4.mProgress);
                        break;
                    case 69:
                        constraint.layout.widthPercent = typedArrayObtainStyledAttributes.getFloat(index, 1.0f);
                        break;
                    case 70:
                        constraint.layout.heightPercent = typedArrayObtainStyledAttributes.getFloat(index, 1.0f);
                        break;
                    case 71:
                        Log.e("ConstraintSet", "CURRENTLY UNSUPPORTED");
                        break;
                    case 72:
                        Layout layout49 = constraint.layout;
                        layout49.mBarrierDirection = typedArrayObtainStyledAttributes.getInt(index, layout49.mBarrierDirection);
                        break;
                    case 73:
                        Layout layout50 = constraint.layout;
                        layout50.mBarrierMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout50.mBarrierMargin);
                        break;
                    case 74:
                        constraint.layout.mReferenceIdString = typedArrayObtainStyledAttributes.getString(index);
                        break;
                    case 75:
                        Layout layout51 = constraint.layout;
                        layout51.mBarrierAllowsGoneWidgets = typedArrayObtainStyledAttributes.getBoolean(index, layout51.mBarrierAllowsGoneWidgets);
                        break;
                    case 76:
                        Motion motion4 = constraint.motion;
                        motion4.mPathMotionArc = typedArrayObtainStyledAttributes.getInt(index, motion4.mPathMotionArc);
                        break;
                    case 77:
                        constraint.layout.mConstraintTag = typedArrayObtainStyledAttributes.getString(index);
                        break;
                    case 78:
                        PropertySet propertySet5 = constraint.propertySet;
                        propertySet5.mVisibilityMode = typedArrayObtainStyledAttributes.getInt(index, propertySet5.mVisibilityMode);
                        break;
                    case 79:
                        Motion motion5 = constraint.motion;
                        motion5.mMotionStagger = typedArrayObtainStyledAttributes.getFloat(index, motion5.mMotionStagger);
                        break;
                    case 80:
                        Layout layout52 = constraint.layout;
                        layout52.constrainedWidth = typedArrayObtainStyledAttributes.getBoolean(index, layout52.constrainedWidth);
                        break;
                    case 81:
                        Layout layout53 = constraint.layout;
                        layout53.constrainedHeight = typedArrayObtainStyledAttributes.getBoolean(index, layout53.constrainedHeight);
                        break;
                    case 82:
                        Motion motion6 = constraint.motion;
                        motion6.mAnimateCircleAngleTo = typedArrayObtainStyledAttributes.getInteger(index, motion6.mAnimateCircleAngleTo);
                        break;
                    case 83:
                        Transform transform12 = constraint.transform;
                        transform12.transformPivotTarget = f(typedArrayObtainStyledAttributes, index, transform12.transformPivotTarget);
                        break;
                    case 84:
                        Motion motion7 = constraint.motion;
                        motion7.mQuantizeMotionSteps = typedArrayObtainStyledAttributes.getInteger(index, motion7.mQuantizeMotionSteps);
                        break;
                    case 85:
                        Motion motion8 = constraint.motion;
                        motion8.mQuantizeMotionPhase = typedArrayObtainStyledAttributes.getFloat(index, motion8.mQuantizeMotionPhase);
                        break;
                    case 86:
                        int i3 = typedArrayObtainStyledAttributes.peekValue(index).type;
                        Motion motion9 = constraint.motion;
                        if (i3 == 1) {
                            motion9.mQuantizeInterpolatorID = typedArrayObtainStyledAttributes.getResourceId(index, -1);
                            Motion motion10 = constraint.motion;
                            if (motion10.mQuantizeInterpolatorID != -1) {
                                motion10.mQuantizeInterpolatorType = -2;
                            }
                        } else if (i3 == 3) {
                            motion9.mQuantizeInterpolatorString = typedArrayObtainStyledAttributes.getString(index);
                            int iIndexOf = constraint.motion.mQuantizeInterpolatorString.indexOf("/");
                            Motion motion11 = constraint.motion;
                            if (iIndexOf > 0) {
                                motion11.mQuantizeInterpolatorID = typedArrayObtainStyledAttributes.getResourceId(index, -1);
                                constraint.motion.mQuantizeInterpolatorType = -2;
                            } else {
                                motion11.mQuantizeInterpolatorType = -1;
                            }
                        } else {
                            motion9.mQuantizeInterpolatorType = typedArrayObtainStyledAttributes.getInteger(index, motion9.mQuantizeInterpolatorID);
                        }
                        break;
                    case 87:
                        Log.w("ConstraintSet", "unused attribute 0x" + Integer.toHexString(index) + "   " + sparseIntArray.get(index));
                        break;
                    case 88:
                    case 89:
                    case 90:
                    default:
                        Log.w("ConstraintSet", "Unknown attribute 0x" + Integer.toHexString(index) + "   " + sparseIntArray.get(index));
                        break;
                    case 91:
                        Layout layout54 = constraint.layout;
                        layout54.baselineToTop = f(typedArrayObtainStyledAttributes, index, layout54.baselineToTop);
                        break;
                    case 92:
                        Layout layout55 = constraint.layout;
                        layout55.baselineToBottom = f(typedArrayObtainStyledAttributes, index, layout55.baselineToBottom);
                        break;
                    case 93:
                        Layout layout56 = constraint.layout;
                        layout56.baselineMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout56.baselineMargin);
                        break;
                    case 94:
                        Layout layout57 = constraint.layout;
                        layout57.goneBaselineMargin = typedArrayObtainStyledAttributes.getDimensionPixelSize(index, layout57.goneBaselineMargin);
                        break;
                    case 95:
                        g(constraint.layout, typedArrayObtainStyledAttributes, index, 0);
                        break;
                    case 96:
                        g(constraint.layout, typedArrayObtainStyledAttributes, index, 1);
                        break;
                    case 97:
                        Layout layout58 = constraint.layout;
                        layout58.mWrapBehavior = typedArrayObtainStyledAttributes.getInt(index, layout58.mWrapBehavior);
                        break;
                }
            }
            Layout layout59 = constraint.layout;
            if (layout59.mReferenceIdString != null) {
                layout59.mReferenceIds = null;
            }
        }
        typedArrayObtainStyledAttributes.recycle();
        return constraint;
    }

    public static int f(TypedArray typedArray, int i, int i2) {
        int resourceId = typedArray.getResourceId(i, i2);
        return resourceId == -1 ? typedArray.getInt(i, -1) : resourceId;
    }

    /* JADX WARN: Code duplicated, block: B:123:? A[RETURN, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:20:0x0036  */
    /* JADX WARN: Code duplicated, block: B:22:0x003a  */
    /* JADX WARN: Code duplicated, block: B:24:0x003f  */
    /* JADX WARN: Code duplicated, block: B:26:0x0044  */
    /* JADX WARN: Code duplicated, block: B:28:0x0048  */
    /* JADX WARN: Code duplicated, block: B:30:0x004c  */
    /* JADX WARN: Code duplicated, block: B:32:0x0051  */
    /* JADX WARN: Code duplicated, block: B:34:0x0056  */
    /* JADX WARN: Code duplicated, block: B:36:0x005a  */
    /* JADX WARN: Code duplicated, block: B:38:0x005e  */
    /* JADX WARN: Code duplicated, block: B:40:0x0067  */
    public static void g(Object obj, TypedArray typedArray, int i, int i2) {
        int dimensionPixelSize;
        Constraint.Delta delta;
        Layout layout;
        ConstraintLayout.LayoutParams layoutParams;
        if (obj == null) {
            return;
        }
        int i3 = typedArray.peekValue(i).type;
        boolean z = true;
        int i4 = 0;
        if (i3 != 3) {
            if (i3 != 5) {
                dimensionPixelSize = typedArray.getInt(i, 0);
                if (dimensionPixelSize == -4) {
                    i4 = -2;
                } else if (dimensionPixelSize == -3 || (dimensionPixelSize != -2 && dimensionPixelSize != -1)) {
                    z = false;
                }
                if (obj instanceof ConstraintLayout.LayoutParams) {
                    layoutParams = (ConstraintLayout.LayoutParams) obj;
                    if (i2 == 0) {
                        ((ViewGroup.MarginLayoutParams) layoutParams).width = i4;
                        layoutParams.constrainedWidth = z;
                        return;
                    } else {
                        ((ViewGroup.MarginLayoutParams) layoutParams).height = i4;
                        layoutParams.constrainedHeight = z;
                        return;
                    }
                }
                if (obj instanceof Layout) {
                    layout = (Layout) obj;
                    if (i2 == 0) {
                        layout.mWidth = i4;
                        layout.constrainedWidth = z;
                        return;
                    } else {
                        layout.mHeight = i4;
                        layout.constrainedHeight = z;
                        return;
                    }
                }
                if (obj instanceof Constraint.Delta) {
                    delta = (Constraint.Delta) obj;
                    if (i2 == 0) {
                        delta.b(23, i4);
                        delta.d(80, z);
                        return;
                    } else {
                        delta.b(21, i4);
                        delta.d(81, z);
                        return;
                    }
                }
                return;
            }
            dimensionPixelSize = typedArray.getDimensionPixelSize(i, 0);
            z = false;
            i4 = dimensionPixelSize;
            if (obj instanceof ConstraintLayout.LayoutParams) {
                layoutParams = (ConstraintLayout.LayoutParams) obj;
                if (i2 == 0) {
                    ((ViewGroup.MarginLayoutParams) layoutParams).width = i4;
                    layoutParams.constrainedWidth = z;
                    return;
                } else {
                    ((ViewGroup.MarginLayoutParams) layoutParams).height = i4;
                    layoutParams.constrainedHeight = z;
                    return;
                }
            }
            if (obj instanceof Layout) {
                layout = (Layout) obj;
                if (i2 == 0) {
                    layout.mWidth = i4;
                    layout.constrainedWidth = z;
                    return;
                } else {
                    layout.mHeight = i4;
                    layout.constrainedHeight = z;
                    return;
                }
            }
            if (obj instanceof Constraint.Delta) {
                delta = (Constraint.Delta) obj;
                if (i2 == 0) {
                    delta.b(23, i4);
                    delta.d(80, z);
                    return;
                } else {
                    delta.b(21, i4);
                    delta.d(81, z);
                    return;
                }
            }
            return;
        }
        String string = typedArray.getString(i);
        if (string == null) {
            return;
        }
        int iIndexOf = string.indexOf(61);
        int length = string.length();
        if (iIndexOf <= 0 || iIndexOf >= length - 1) {
            return;
        }
        String strSubstring = string.substring(0, iIndexOf);
        String strSubstring2 = string.substring(iIndexOf + 1);
        if (strSubstring2.length() > 0) {
            String strTrim = strSubstring.trim();
            String strTrim2 = strSubstring2.trim();
            if ("ratio".equalsIgnoreCase(strTrim)) {
                if (obj instanceof ConstraintLayout.LayoutParams) {
                    ConstraintLayout.LayoutParams layoutParams2 = (ConstraintLayout.LayoutParams) obj;
                    if (i2 == 0) {
                        ((ViewGroup.MarginLayoutParams) layoutParams2).width = 0;
                    } else {
                        ((ViewGroup.MarginLayoutParams) layoutParams2).height = 0;
                    }
                    h(layoutParams2, strTrim2);
                    return;
                }
                if (obj instanceof Layout) {
                    ((Layout) obj).dimensionRatio = strTrim2;
                    return;
                } else {
                    if (obj instanceof Constraint.Delta) {
                        ((Constraint.Delta) obj).c(5, strTrim2);
                        return;
                    }
                    return;
                }
            }
            try {
                if ("weight".equalsIgnoreCase(strTrim)) {
                    float f2 = Float.parseFloat(strTrim2);
                    if (obj instanceof ConstraintLayout.LayoutParams) {
                        ConstraintLayout.LayoutParams layoutParams3 = (ConstraintLayout.LayoutParams) obj;
                        if (i2 == 0) {
                            ((ViewGroup.MarginLayoutParams) layoutParams3).width = 0;
                            layoutParams3.horizontalWeight = f2;
                            return;
                        } else {
                            ((ViewGroup.MarginLayoutParams) layoutParams3).height = 0;
                            layoutParams3.verticalWeight = f2;
                            return;
                        }
                    }
                    if (obj instanceof Layout) {
                        Layout layout2 = (Layout) obj;
                        if (i2 == 0) {
                            layout2.mWidth = 0;
                            layout2.horizontalWeight = f2;
                            return;
                        } else {
                            layout2.mHeight = 0;
                            layout2.verticalWeight = f2;
                            return;
                        }
                    }
                    if (obj instanceof Constraint.Delta) {
                        Constraint.Delta delta2 = (Constraint.Delta) obj;
                        if (i2 == 0) {
                            delta2.b(23, 0);
                            delta2.a(39, f2);
                            return;
                        } else {
                            delta2.b(21, 0);
                            delta2.a(40, f2);
                            return;
                        }
                    }
                    return;
                }
                if ("parent".equalsIgnoreCase(strTrim)) {
                    float fMax = Math.max(qf.HUE_RED, Math.min(1.0f, Float.parseFloat(strTrim2)));
                    if (obj instanceof ConstraintLayout.LayoutParams) {
                        ConstraintLayout.LayoutParams layoutParams4 = (ConstraintLayout.LayoutParams) obj;
                        if (i2 == 0) {
                            ((ViewGroup.MarginLayoutParams) layoutParams4).width = 0;
                            layoutParams4.matchConstraintPercentWidth = fMax;
                            layoutParams4.matchConstraintDefaultWidth = 2;
                            return;
                        } else {
                            ((ViewGroup.MarginLayoutParams) layoutParams4).height = 0;
                            layoutParams4.matchConstraintPercentHeight = fMax;
                            layoutParams4.matchConstraintDefaultHeight = 2;
                            return;
                        }
                    }
                    if (obj instanceof Layout) {
                        Layout layout3 = (Layout) obj;
                        if (i2 == 0) {
                            layout3.mWidth = 0;
                            layout3.widthPercent = fMax;
                            layout3.widthDefault = 2;
                            return;
                        } else {
                            layout3.mHeight = 0;
                            layout3.heightPercent = fMax;
                            layout3.heightDefault = 2;
                            return;
                        }
                    }
                    if (obj instanceof Constraint.Delta) {
                        Constraint.Delta delta3 = (Constraint.Delta) obj;
                        if (i2 == 0) {
                            delta3.b(23, 0);
                            delta3.b(54, 2);
                        } else {
                            delta3.b(21, 0);
                            delta3.b(55, 2);
                        }
                    }
                }
            } catch (NumberFormatException unused) {
            }
        }
    }

    public static void h(ConstraintLayout.LayoutParams layoutParams, String str) {
        if (str != null) {
            int length = str.length();
            int iIndexOf = str.indexOf(44);
            int i = 0;
            int i2 = -1;
            if (iIndexOf > 0 && iIndexOf < length - 1) {
                String strSubstring = str.substring(0, iIndexOf);
                if (!strSubstring.equalsIgnoreCase(ExifInterface.LONGITUDE_WEST)) {
                    i = strSubstring.equalsIgnoreCase("H") ? 1 : -1;
                }
                i2 = i;
                i = iIndexOf + 1;
            }
            int iIndexOf2 = str.indexOf(58);
            try {
                if (iIndexOf2 < 0 || iIndexOf2 >= length - 1) {
                    String strSubstring2 = str.substring(i);
                    if (strSubstring2.length() > 0) {
                        Float.parseFloat(strSubstring2);
                    }
                } else {
                    String strSubstring3 = str.substring(i, iIndexOf2);
                    String strSubstring4 = str.substring(iIndexOf2 + 1);
                    if (strSubstring3.length() > 0 && strSubstring4.length() > 0) {
                        float f2 = Float.parseFloat(strSubstring3);
                        float f3 = Float.parseFloat(strSubstring4);
                        if (f2 > qf.HUE_RED && f3 > qf.HUE_RED) {
                            if (i2 == 1) {
                                Math.abs(f3 / f2);
                            } else {
                                Math.abs(f2 / f3);
                            }
                        }
                    }
                }
            } catch (NumberFormatException unused) {
            }
        }
        layoutParams.dimensionRatio = str;
    }

    public static void i(Constraint constraint, TypedArray typedArray) {
        int indexCount = typedArray.getIndexCount();
        Constraint.Delta delta = new Constraint.Delta();
        constraint.c = delta;
        constraint.motion.mApply = false;
        constraint.layout.mApply = false;
        constraint.propertySet.mApply = false;
        constraint.transform.mApply = false;
        for (int i = 0; i < indexCount; i++) {
            int index = typedArray.getIndex(i);
            int i2 = h.get(index);
            SparseIntArray sparseIntArray = g;
            switch (i2) {
                case 2:
                    delta.b(2, typedArray.getDimensionPixelSize(index, constraint.layout.bottomMargin));
                    break;
                case 3:
                case 4:
                case 9:
                case 10:
                case 25:
                case 26:
                case 29:
                case 30:
                case 32:
                case 33:
                case 35:
                case 36:
                case 61:
                case 88:
                case 89:
                case 90:
                case 91:
                case 92:
                default:
                    Log.w("ConstraintSet", "Unknown attribute 0x" + Integer.toHexString(index) + "   " + sparseIntArray.get(index));
                    break;
                case 5:
                    delta.c(5, typedArray.getString(index));
                    break;
                case 6:
                    delta.b(6, typedArray.getDimensionPixelOffset(index, constraint.layout.editorAbsoluteX));
                    break;
                case 7:
                    delta.b(7, typedArray.getDimensionPixelOffset(index, constraint.layout.editorAbsoluteY));
                    break;
                case 8:
                    delta.b(8, typedArray.getDimensionPixelSize(index, constraint.layout.endMargin));
                    break;
                case 11:
                    delta.b(11, typedArray.getDimensionPixelSize(index, constraint.layout.goneBottomMargin));
                    break;
                case 12:
                    delta.b(12, typedArray.getDimensionPixelSize(index, constraint.layout.goneEndMargin));
                    break;
                case 13:
                    delta.b(13, typedArray.getDimensionPixelSize(index, constraint.layout.goneLeftMargin));
                    break;
                case 14:
                    delta.b(14, typedArray.getDimensionPixelSize(index, constraint.layout.goneRightMargin));
                    break;
                case 15:
                    delta.b(15, typedArray.getDimensionPixelSize(index, constraint.layout.goneStartMargin));
                    break;
                case 16:
                    delta.b(16, typedArray.getDimensionPixelSize(index, constraint.layout.goneTopMargin));
                    break;
                case 17:
                    delta.b(17, typedArray.getDimensionPixelOffset(index, constraint.layout.guideBegin));
                    break;
                case 18:
                    delta.b(18, typedArray.getDimensionPixelOffset(index, constraint.layout.guideEnd));
                    break;
                case 19:
                    delta.a(19, typedArray.getFloat(index, constraint.layout.guidePercent));
                    break;
                case 20:
                    delta.a(20, typedArray.getFloat(index, constraint.layout.horizontalBias));
                    break;
                case 21:
                    delta.b(21, typedArray.getLayoutDimension(index, constraint.layout.mHeight));
                    break;
                case 22:
                    delta.b(22, f[typedArray.getInt(index, constraint.propertySet.visibility)]);
                    break;
                case 23:
                    delta.b(23, typedArray.getLayoutDimension(index, constraint.layout.mWidth));
                    break;
                case 24:
                    delta.b(24, typedArray.getDimensionPixelSize(index, constraint.layout.leftMargin));
                    break;
                case 27:
                    delta.b(27, typedArray.getInt(index, constraint.layout.orientation));
                    break;
                case 28:
                    delta.b(28, typedArray.getDimensionPixelSize(index, constraint.layout.rightMargin));
                    break;
                case 31:
                    delta.b(31, typedArray.getDimensionPixelSize(index, constraint.layout.startMargin));
                    break;
                case 34:
                    delta.b(34, typedArray.getDimensionPixelSize(index, constraint.layout.topMargin));
                    break;
                case 37:
                    delta.a(37, typedArray.getFloat(index, constraint.layout.verticalBias));
                    break;
                case 38:
                    int resourceId = typedArray.getResourceId(index, constraint.a);
                    constraint.a = resourceId;
                    delta.b(38, resourceId);
                    break;
                case 39:
                    delta.a(39, typedArray.getFloat(index, constraint.layout.horizontalWeight));
                    break;
                case 40:
                    delta.a(40, typedArray.getFloat(index, constraint.layout.verticalWeight));
                    break;
                case 41:
                    delta.b(41, typedArray.getInt(index, constraint.layout.horizontalChainStyle));
                    break;
                case 42:
                    delta.b(42, typedArray.getInt(index, constraint.layout.verticalChainStyle));
                    break;
                case 43:
                    delta.a(43, typedArray.getFloat(index, constraint.propertySet.alpha));
                    break;
                case 44:
                    delta.d(44, true);
                    delta.a(44, typedArray.getDimension(index, constraint.transform.elevation));
                    break;
                case 45:
                    delta.a(45, typedArray.getFloat(index, constraint.transform.rotationX));
                    break;
                case 46:
                    delta.a(46, typedArray.getFloat(index, constraint.transform.rotationY));
                    break;
                case 47:
                    delta.a(47, typedArray.getFloat(index, constraint.transform.scaleX));
                    break;
                case 48:
                    delta.a(48, typedArray.getFloat(index, constraint.transform.scaleY));
                    break;
                case 49:
                    delta.a(49, typedArray.getDimension(index, constraint.transform.transformPivotX));
                    break;
                case 50:
                    delta.a(50, typedArray.getDimension(index, constraint.transform.transformPivotY));
                    break;
                case 51:
                    delta.a(51, typedArray.getDimension(index, constraint.transform.translationX));
                    break;
                case 52:
                    delta.a(52, typedArray.getDimension(index, constraint.transform.translationY));
                    break;
                case 53:
                    delta.a(53, typedArray.getDimension(index, constraint.transform.translationZ));
                    break;
                case 54:
                    delta.b(54, typedArray.getInt(index, constraint.layout.widthDefault));
                    break;
                case 55:
                    delta.b(55, typedArray.getInt(index, constraint.layout.heightDefault));
                    break;
                case 56:
                    delta.b(56, typedArray.getDimensionPixelSize(index, constraint.layout.widthMax));
                    break;
                case 57:
                    delta.b(57, typedArray.getDimensionPixelSize(index, constraint.layout.heightMax));
                    break;
                case 58:
                    delta.b(58, typedArray.getDimensionPixelSize(index, constraint.layout.widthMin));
                    break;
                case 59:
                    delta.b(59, typedArray.getDimensionPixelSize(index, constraint.layout.heightMin));
                    break;
                case 60:
                    delta.a(60, typedArray.getFloat(index, constraint.transform.rotation));
                    break;
                case 62:
                    delta.b(62, typedArray.getDimensionPixelSize(index, constraint.layout.circleRadius));
                    break;
                case 63:
                    delta.a(63, typedArray.getFloat(index, constraint.layout.circleAngle));
                    break;
                case 64:
                    delta.b(64, f(typedArray, index, constraint.motion.mAnimateRelativeTo));
                    break;
                case 65:
                    if (typedArray.peekValue(index).type == 3) {
                        delta.c(65, typedArray.getString(index));
                    } else {
                        delta.c(65, Easing.NAMED_EASING[typedArray.getInteger(index, 0)]);
                    }
                    break;
                case 66:
                    delta.b(66, typedArray.getInt(index, 0));
                    break;
                case 67:
                    delta.a(67, typedArray.getFloat(index, constraint.motion.mPathRotate));
                    break;
                case 68:
                    delta.a(68, typedArray.getFloat(index, constraint.propertySet.mProgress));
                    break;
                case 69:
                    delta.a(69, typedArray.getFloat(index, 1.0f));
                    break;
                case 70:
                    delta.a(70, typedArray.getFloat(index, 1.0f));
                    break;
                case 71:
                    Log.e("ConstraintSet", "CURRENTLY UNSUPPORTED");
                    break;
                case 72:
                    delta.b(72, typedArray.getInt(index, constraint.layout.mBarrierDirection));
                    break;
                case 73:
                    delta.b(73, typedArray.getDimensionPixelSize(index, constraint.layout.mBarrierMargin));
                    break;
                case 74:
                    delta.c(74, typedArray.getString(index));
                    break;
                case 75:
                    delta.d(75, typedArray.getBoolean(index, constraint.layout.mBarrierAllowsGoneWidgets));
                    break;
                case 76:
                    delta.b(76, typedArray.getInt(index, constraint.motion.mPathMotionArc));
                    break;
                case 77:
                    delta.c(77, typedArray.getString(index));
                    break;
                case 78:
                    delta.b(78, typedArray.getInt(index, constraint.propertySet.mVisibilityMode));
                    break;
                case 79:
                    delta.a(79, typedArray.getFloat(index, constraint.motion.mMotionStagger));
                    break;
                case 80:
                    delta.d(80, typedArray.getBoolean(index, constraint.layout.constrainedWidth));
                    break;
                case 81:
                    delta.d(81, typedArray.getBoolean(index, constraint.layout.constrainedHeight));
                    break;
                case 82:
                    delta.b(82, typedArray.getInteger(index, constraint.motion.mAnimateCircleAngleTo));
                    break;
                case 83:
                    delta.b(83, f(typedArray, index, constraint.transform.transformPivotTarget));
                    break;
                case 84:
                    delta.b(84, typedArray.getInteger(index, constraint.motion.mQuantizeMotionSteps));
                    break;
                case 85:
                    delta.a(85, typedArray.getFloat(index, constraint.motion.mQuantizeMotionPhase));
                    break;
                case 86:
                    int i3 = typedArray.peekValue(index).type;
                    Motion motion = constraint.motion;
                    if (i3 == 1) {
                        motion.mQuantizeInterpolatorID = typedArray.getResourceId(index, -1);
                        delta.b(89, constraint.motion.mQuantizeInterpolatorID);
                        Motion motion2 = constraint.motion;
                        if (motion2.mQuantizeInterpolatorID != -1) {
                            motion2.mQuantizeInterpolatorType = -2;
                            delta.b(88, -2);
                        }
                    } else if (i3 == 3) {
                        motion.mQuantizeInterpolatorString = typedArray.getString(index);
                        delta.c(90, constraint.motion.mQuantizeInterpolatorString);
                        int iIndexOf = constraint.motion.mQuantizeInterpolatorString.indexOf("/");
                        Motion motion3 = constraint.motion;
                        if (iIndexOf > 0) {
                            motion3.mQuantizeInterpolatorID = typedArray.getResourceId(index, -1);
                            delta.b(89, constraint.motion.mQuantizeInterpolatorID);
                            constraint.motion.mQuantizeInterpolatorType = -2;
                            delta.b(88, -2);
                        } else {
                            motion3.mQuantizeInterpolatorType = -1;
                            delta.b(88, -1);
                        }
                    } else {
                        motion.mQuantizeInterpolatorType = typedArray.getInteger(index, motion.mQuantizeInterpolatorID);
                        delta.b(88, constraint.motion.mQuantizeInterpolatorType);
                    }
                    break;
                case 87:
                    Log.w("ConstraintSet", "unused attribute 0x" + Integer.toHexString(index) + "   " + sparseIntArray.get(index));
                    break;
                case 93:
                    delta.b(93, typedArray.getDimensionPixelSize(index, constraint.layout.baselineMargin));
                    break;
                case 94:
                    delta.b(94, typedArray.getDimensionPixelSize(index, constraint.layout.goneBaselineMargin));
                    break;
                case 95:
                    g(delta, typedArray, index, 0);
                    break;
                case 96:
                    g(delta, typedArray, index, 1);
                    break;
                case 97:
                    delta.b(97, typedArray.getInt(index, constraint.layout.mWrapBehavior));
                    break;
                case 98:
                    if (MotionLayout.IS_IN_EDIT_MODE) {
                        int resourceId2 = typedArray.getResourceId(index, constraint.a);
                        constraint.a = resourceId2;
                        if (resourceId2 == -1) {
                            constraint.b = typedArray.getString(index);
                        }
                    } else if (typedArray.peekValue(index).type == 3) {
                        constraint.b = typedArray.getString(index);
                    } else {
                        constraint.a = typedArray.getResourceId(index, constraint.a);
                    }
                    break;
                case 99:
                    delta.d(99, typedArray.getBoolean(index, constraint.layout.guidelineUseRtl));
                    break;
            }
        }
    }

    public static String j(int i) {
        switch (i) {
            case 1:
                return "left";
            case 2:
                return "right";
            case 3:
                return "top";
            case 4:
                return "bottom";
            case 5:
                return "baseline";
            case 6:
                return "start";
            case 7:
                return "end";
            default:
                return AdError.UNDEFINED_DOMAIN;
        }
    }

    public final void a(ConstraintAttribute.AttributeType attributeType, String... strArr) {
        for (int i = 0; i < strArr.length; i++) {
            String str = strArr[i];
            HashMap map = this.c;
            if (map.containsKey(str)) {
                ConstraintAttribute constraintAttribute = (ConstraintAttribute) map.get(strArr[i]);
                if (constraintAttribute != null && constraintAttribute.getType() != attributeType) {
                    cs.a(constraintAttribute.getType().name(), "ConstraintAttribute is already a ");
                    return;
                }
            } else {
                map.put(strArr[i], new ConstraintAttribute(strArr[i], attributeType));
            }
        }
    }

    public void addColorAttributes(String... strArr) {
        a(ConstraintAttribute.AttributeType.COLOR_TYPE, strArr);
    }

    public void addFloatAttributes(String... strArr) {
        a(ConstraintAttribute.AttributeType.FLOAT_TYPE, strArr);
    }

    public void addIntAttributes(String... strArr) {
        a(ConstraintAttribute.AttributeType.INT_TYPE, strArr);
    }

    public void addStringAttributes(String... strArr) {
        a(ConstraintAttribute.AttributeType.STRING_TYPE, strArr);
    }

    public void addToHorizontalChain(int i, int i2, int i3) {
        connect(i, 1, i2, i2 == 0 ? 1 : 2, 0);
        connect(i, 2, i3, i3 == 0 ? 2 : 1, 0);
        if (i2 != 0) {
            connect(i2, 2, i, 1, 0);
        }
        if (i3 != 0) {
            connect(i3, 1, i, 2, 0);
        }
    }

    public void addToHorizontalChainRTL(int i, int i2, int i3) {
        connect(i, 6, i2, i2 == 0 ? 6 : 7, 0);
        connect(i, 7, i3, i3 == 0 ? 7 : 6, 0);
        if (i2 != 0) {
            connect(i2, 7, i, 6, 0);
        }
        if (i3 != 0) {
            connect(i3, 6, i, 7, 0);
        }
    }

    public void addToVerticalChain(int i, int i2, int i3) {
        connect(i, 3, i2, i2 == 0 ? 3 : 4, 0);
        connect(i, 4, i3, i3 == 0 ? 4 : 3, 0);
        if (i2 != 0) {
            connect(i2, 4, i, 3, 0);
        }
        if (i3 != 0) {
            connect(i3, 3, i, 4, 0);
        }
    }

    public void applyCustomAttributes(ConstraintLayout constraintLayout) {
        Constraint constraint;
        int childCount = constraintLayout.getChildCount();
        for (int i = 0; i < childCount; i++) {
            View childAt = constraintLayout.getChildAt(i);
            int id = childAt.getId();
            Integer numValueOf = Integer.valueOf(id);
            HashMap map = this.e;
            if (!map.containsKey(numValueOf)) {
                Log.w("ConstraintSet", "id unknown " + Debug.getName(childAt));
            } else if (this.d && id == -1) {
                t31.b("All children of ConstraintLayout must have ids to use ConstraintSet");
                return;
            } else if (map.containsKey(Integer.valueOf(id)) && (constraint = (Constraint) map.get(Integer.valueOf(id))) != null) {
                ConstraintAttribute.setAttributes(childAt, constraint.mCustomConstraints);
            }
        }
    }

    public void applyDeltaFrom(ConstraintSet constraintSet) {
        for (Constraint constraint : constraintSet.e.values()) {
            if (constraint.c != null) {
                if (constraint.b == null) {
                    constraint.c.e(getConstraint(constraint.a));
                } else {
                    Iterator it = this.e.keySet().iterator();
                    while (it.hasNext()) {
                        Constraint constraint2 = getConstraint(((Integer) it.next()).intValue());
                        String str = constraint2.layout.mConstraintTag;
                        if (str != null && constraint.b.matches(str)) {
                            constraint.c.e(constraint2);
                            constraint2.mCustomConstraints.putAll((HashMap) constraint.mCustomConstraints.clone());
                        }
                    }
                }
            }
        }
    }

    public void applyTo(ConstraintLayout constraintLayout) {
        b(constraintLayout, true);
        constraintLayout.setConstraintSet(null);
        constraintLayout.requestLayout();
    }

    public void applyToHelper(ConstraintHelper constraintHelper, ConstraintWidget constraintWidget, ConstraintLayout.LayoutParams layoutParams, SparseArray<ConstraintWidget> sparseArray) {
        Constraint constraint;
        int id = constraintHelper.getId();
        Integer numValueOf = Integer.valueOf(id);
        HashMap map = this.e;
        if (map.containsKey(numValueOf) && (constraint = (Constraint) map.get(Integer.valueOf(id))) != null && (constraintWidget instanceof HelperWidget)) {
            constraintHelper.loadParameters(constraint, (HelperWidget) constraintWidget, layoutParams, sparseArray);
        }
    }

    public void applyToLayoutParams(int i, ConstraintLayout.LayoutParams layoutParams) {
        Constraint constraint;
        Integer numValueOf = Integer.valueOf(i);
        HashMap map = this.e;
        if (!map.containsKey(numValueOf) || (constraint = (Constraint) map.get(Integer.valueOf(i))) == null) {
            return;
        }
        constraint.applyTo(layoutParams);
    }

    public void applyToWithoutCustom(ConstraintLayout constraintLayout) {
        b(constraintLayout, false);
        constraintLayout.setConstraintSet(null);
    }

    public final void b(ConstraintLayout constraintLayout, boolean z) {
        int childCount = constraintLayout.getChildCount();
        HashMap map = this.e;
        HashSet<Integer> hashSet = new HashSet(map.keySet());
        for (int i = 0; i < childCount; i++) {
            View childAt = constraintLayout.getChildAt(i);
            int id = childAt.getId();
            if (!map.containsKey(Integer.valueOf(id))) {
                Log.w("ConstraintSet", "id unknown " + Debug.getName(childAt));
            } else {
                if (this.d && id == -1) {
                    t31.b("All children of ConstraintLayout must have ids to use ConstraintSet");
                    return;
                }
                if (id != -1) {
                    if (map.containsKey(Integer.valueOf(id))) {
                        hashSet.remove(Integer.valueOf(id));
                        Constraint constraint = (Constraint) map.get(Integer.valueOf(id));
                        if (constraint != null) {
                            if (childAt instanceof Barrier) {
                                constraint.layout.mHelperType = 1;
                                Barrier barrier = (Barrier) childAt;
                                barrier.setId(id);
                                barrier.setType(constraint.layout.mBarrierDirection);
                                barrier.setMargin(constraint.layout.mBarrierMargin);
                                barrier.setAllowsGoneWidget(constraint.layout.mBarrierAllowsGoneWidgets);
                                Layout layout = constraint.layout;
                                int[] iArr = layout.mReferenceIds;
                                if (iArr != null) {
                                    barrier.setReferencedIds(iArr);
                                } else {
                                    String str = layout.mReferenceIdString;
                                    if (str != null) {
                                        layout.mReferenceIds = c(barrier, str);
                                        barrier.setReferencedIds(constraint.layout.mReferenceIds);
                                    }
                                }
                            }
                            ConstraintLayout.LayoutParams layoutParams = (ConstraintLayout.LayoutParams) childAt.getLayoutParams();
                            layoutParams.validate();
                            constraint.applyTo(layoutParams);
                            if (z) {
                                ConstraintAttribute.setAttributes(childAt, constraint.mCustomConstraints);
                            }
                            childAt.setLayoutParams(layoutParams);
                            PropertySet propertySet = constraint.propertySet;
                            if (propertySet.mVisibilityMode == 0) {
                                childAt.setVisibility(propertySet.visibility);
                            }
                            childAt.setAlpha(constraint.propertySet.alpha);
                            childAt.setRotation(constraint.transform.rotation);
                            childAt.setRotationX(constraint.transform.rotationX);
                            childAt.setRotationY(constraint.transform.rotationY);
                            childAt.setScaleX(constraint.transform.scaleX);
                            childAt.setScaleY(constraint.transform.scaleY);
                            Transform transform = constraint.transform;
                            if (transform.transformPivotTarget != -1) {
                                View viewFindViewById = ((View) childAt.getParent()).findViewById(constraint.transform.transformPivotTarget);
                                if (viewFindViewById != null) {
                                    float bottom = (viewFindViewById.getBottom() + viewFindViewById.getTop()) / 2.0f;
                                    float right = (viewFindViewById.getRight() + viewFindViewById.getLeft()) / 2.0f;
                                    if (childAt.getRight() - childAt.getLeft() > 0 && childAt.getBottom() - childAt.getTop() > 0) {
                                        float left = right - childAt.getLeft();
                                        float top = bottom - childAt.getTop();
                                        childAt.setPivotX(left);
                                        childAt.setPivotY(top);
                                    }
                                }
                            } else {
                                if (!Float.isNaN(transform.transformPivotX)) {
                                    childAt.setPivotX(constraint.transform.transformPivotX);
                                }
                                if (!Float.isNaN(constraint.transform.transformPivotY)) {
                                    childAt.setPivotY(constraint.transform.transformPivotY);
                                }
                            }
                            childAt.setTranslationX(constraint.transform.translationX);
                            childAt.setTranslationY(constraint.transform.translationY);
                            childAt.setTranslationZ(constraint.transform.translationZ);
                            Transform transform2 = constraint.transform;
                            if (transform2.applyElevation) {
                                childAt.setElevation(transform2.elevation);
                            }
                        }
                    } else {
                        Log.v("ConstraintSet", "WARNING NO CONSTRAINTS for view " + id);
                    }
                }
            }
        }
        for (Integer num : hashSet) {
            Constraint constraint2 = (Constraint) map.get(num);
            if (constraint2 != null) {
                if (constraint2.layout.mHelperType == 1) {
                    Barrier barrier2 = new Barrier(constraintLayout.getContext());
                    barrier2.setId(num.intValue());
                    Layout layout2 = constraint2.layout;
                    int[] iArr2 = layout2.mReferenceIds;
                    if (iArr2 != null) {
                        barrier2.setReferencedIds(iArr2);
                    } else {
                        String str2 = layout2.mReferenceIdString;
                        if (str2 != null) {
                            layout2.mReferenceIds = c(barrier2, str2);
                            barrier2.setReferencedIds(constraint2.layout.mReferenceIds);
                        }
                    }
                    barrier2.setType(constraint2.layout.mBarrierDirection);
                    barrier2.setMargin(constraint2.layout.mBarrierMargin);
                    String str3 = ConstraintLayout.VERSION;
                    ConstraintLayout.LayoutParams layoutParams2 = new ConstraintLayout.LayoutParams(-2, -2);
                    barrier2.validateParams();
                    constraint2.applyTo(layoutParams2);
                    constraintLayout.addView(barrier2, layoutParams2);
                }
                if (constraint2.layout.mIsGuideline) {
                    View guideline = new Guideline(constraintLayout.getContext());
                    guideline.setId(num.intValue());
                    String str4 = ConstraintLayout.VERSION;
                    ConstraintLayout.LayoutParams layoutParams3 = new ConstraintLayout.LayoutParams(-2, -2);
                    constraint2.applyTo(layoutParams3);
                    constraintLayout.addView(guideline, layoutParams3);
                }
            }
        }
        for (int i2 = 0; i2 < childCount; i2++) {
            View childAt2 = constraintLayout.getChildAt(i2);
            if (childAt2 instanceof ConstraintHelper) {
                ((ConstraintHelper) childAt2).applyLayoutFeaturesInConstraintSet(constraintLayout);
            }
        }
    }

    public void center(int i, int i2, int i3, int i4, int i5, int i6, int i7, float f2) {
        if (i4 < 0) {
            jj1.h("margin must be > 0");
            return;
        }
        if (i7 < 0) {
            jj1.h("margin must be > 0");
            return;
        }
        if (f2 <= qf.HUE_RED || f2 > 1.0f) {
            jj1.h("bias must be between 0 and 1 inclusive");
            return;
        }
        HashMap map = this.e;
        if (i3 == 1 || i3 == 2) {
            connect(i, 1, i2, i3, i4);
            connect(i, 2, i5, i6, i7);
            Constraint constraint = (Constraint) map.get(Integer.valueOf(i));
            if (constraint != null) {
                constraint.layout.horizontalBias = f2;
                return;
            }
            return;
        }
        if (i3 == 6 || i3 == 7) {
            connect(i, 6, i2, i3, i4);
            connect(i, 7, i5, i6, i7);
            Constraint constraint2 = (Constraint) map.get(Integer.valueOf(i));
            if (constraint2 != null) {
                constraint2.layout.horizontalBias = f2;
                return;
            }
            return;
        }
        connect(i, 3, i2, i3, i4);
        connect(i, 4, i5, i6, i7);
        Constraint constraint3 = (Constraint) map.get(Integer.valueOf(i));
        if (constraint3 != null) {
            constraint3.layout.verticalBias = f2;
        }
    }

    public void centerHorizontally(int i, int i2) {
        if (i2 == 0) {
            center(i, 0, 1, 0, 0, 2, 0, 0.5f);
        } else {
            center(i, i2, 2, 0, i2, 1, 0, 0.5f);
        }
    }

    public void centerHorizontallyRtl(int i, int i2) {
        if (i2 == 0) {
            center(i, 0, 6, 0, 0, 7, 0, 0.5f);
        } else {
            center(i, i2, 7, 0, i2, 6, 0, 0.5f);
        }
    }

    public void centerVertically(int i, int i2) {
        if (i2 == 0) {
            center(i, 0, 3, 0, 0, 4, 0, 0.5f);
        } else {
            center(i, i2, 4, 0, i2, 3, 0, 0.5f);
        }
    }

    public void clear(int i, int i2) {
        Constraint constraint;
        Integer numValueOf = Integer.valueOf(i);
        HashMap map = this.e;
        if (!map.containsKey(numValueOf) || (constraint = (Constraint) map.get(Integer.valueOf(i))) == null) {
            return;
        }
        switch (i2) {
            case 1:
                Layout layout = constraint.layout;
                layout.leftToRight = -1;
                layout.leftToLeft = -1;
                layout.leftMargin = -1;
                layout.goneLeftMargin = Integer.MIN_VALUE;
                break;
            case 2:
                Layout layout2 = constraint.layout;
                layout2.rightToRight = -1;
                layout2.rightToLeft = -1;
                layout2.rightMargin = -1;
                layout2.goneRightMargin = Integer.MIN_VALUE;
                break;
            case 3:
                Layout layout3 = constraint.layout;
                layout3.topToBottom = -1;
                layout3.topToTop = -1;
                layout3.topMargin = 0;
                layout3.goneTopMargin = Integer.MIN_VALUE;
                break;
            case 4:
                Layout layout4 = constraint.layout;
                layout4.bottomToTop = -1;
                layout4.bottomToBottom = -1;
                layout4.bottomMargin = 0;
                layout4.goneBottomMargin = Integer.MIN_VALUE;
                break;
            case 5:
                Layout layout5 = constraint.layout;
                layout5.baselineToBaseline = -1;
                layout5.baselineToTop = -1;
                layout5.baselineToBottom = -1;
                layout5.baselineMargin = 0;
                layout5.goneBaselineMargin = Integer.MIN_VALUE;
                break;
            case 6:
                Layout layout6 = constraint.layout;
                layout6.startToEnd = -1;
                layout6.startToStart = -1;
                layout6.startMargin = 0;
                layout6.goneStartMargin = Integer.MIN_VALUE;
                break;
            case 7:
                Layout layout7 = constraint.layout;
                layout7.endToStart = -1;
                layout7.endToEnd = -1;
                layout7.endMargin = 0;
                layout7.goneEndMargin = Integer.MIN_VALUE;
                break;
            case 8:
                Layout layout8 = constraint.layout;
                layout8.circleAngle = -1.0f;
                layout8.circleRadius = -1;
                layout8.circleConstraint = -1;
                break;
            default:
                jj1.h("unknown constraint");
                break;
        }
    }

    public void clone(ConstraintLayout constraintLayout) {
        int childCount = constraintLayout.getChildCount();
        HashMap map = this.e;
        map.clear();
        for (int i = 0; i < childCount; i++) {
            View childAt = constraintLayout.getChildAt(i);
            ConstraintLayout.LayoutParams layoutParams = (ConstraintLayout.LayoutParams) childAt.getLayoutParams();
            int id = childAt.getId();
            if (this.d && id == -1) {
                t31.b("All children of ConstraintLayout must have ids to use ConstraintSet");
                return;
            }
            if (!map.containsKey(Integer.valueOf(id))) {
                map.put(Integer.valueOf(id), new Constraint());
            }
            Constraint constraint = (Constraint) map.get(Integer.valueOf(id));
            if (constraint != null) {
                constraint.mCustomConstraints = ConstraintAttribute.extractAttributes(this.c, childAt);
                constraint.a(id, layoutParams);
                constraint.propertySet.visibility = childAt.getVisibility();
                constraint.propertySet.alpha = childAt.getAlpha();
                constraint.transform.rotation = childAt.getRotation();
                constraint.transform.rotationX = childAt.getRotationX();
                constraint.transform.rotationY = childAt.getRotationY();
                constraint.transform.scaleX = childAt.getScaleX();
                constraint.transform.scaleY = childAt.getScaleY();
                float pivotX = childAt.getPivotX();
                float pivotY = childAt.getPivotY();
                if (pivotX != 0.0d || pivotY != 0.0d) {
                    Transform transform = constraint.transform;
                    transform.transformPivotX = pivotX;
                    transform.transformPivotY = pivotY;
                }
                constraint.transform.translationX = childAt.getTranslationX();
                constraint.transform.translationY = childAt.getTranslationY();
                constraint.transform.translationZ = childAt.getTranslationZ();
                Transform transform2 = constraint.transform;
                if (transform2.applyElevation) {
                    transform2.elevation = childAt.getElevation();
                }
                if (childAt instanceof Barrier) {
                    Barrier barrier = (Barrier) childAt;
                    constraint.layout.mBarrierAllowsGoneWidgets = barrier.getAllowsGoneWidget();
                    constraint.layout.mReferenceIds = barrier.getReferencedIds();
                    constraint.layout.mBarrierDirection = barrier.getType();
                    constraint.layout.mBarrierMargin = barrier.getMargin();
                }
            }
        }
    }

    public void connect(int i, int i2, int i3, int i4, int i5) {
        Layout layout;
        Layout layout2;
        Layout layout3;
        Layout layout4;
        Layout layout5;
        Layout layout6;
        Integer numValueOf = Integer.valueOf(i);
        HashMap map = this.e;
        if (!map.containsKey(numValueOf)) {
            map.put(Integer.valueOf(i), new Constraint());
        }
        Constraint constraint = (Constraint) map.get(Integer.valueOf(i));
        if (constraint == null) {
        }
        switch (i2) {
            case 1:
                if (i4 == 1) {
                    layout = constraint.layout;
                    layout.leftToLeft = i3;
                    layout.leftToRight = -1;
                } else if (i4 != 2) {
                    my1.j(j(i4), "Left to ", " undefined");
                } else {
                    layout = constraint.layout;
                    layout.leftToRight = i3;
                    layout.leftToLeft = -1;
                }
                layout.leftMargin = i5;
                break;
            case 2:
                if (i4 == 1) {
                    layout2 = constraint.layout;
                    layout2.rightToLeft = i3;
                    layout2.rightToRight = -1;
                } else if (i4 != 2) {
                    my1.j(j(i4), "right to ", " undefined");
                } else {
                    layout2 = constraint.layout;
                    layout2.rightToRight = i3;
                    layout2.rightToLeft = -1;
                }
                layout2.rightMargin = i5;
                break;
            case 3:
                if (i4 == 3) {
                    layout3 = constraint.layout;
                    layout3.topToTop = i3;
                    layout3.topToBottom = -1;
                    layout3.baselineToBaseline = -1;
                    layout3.baselineToTop = -1;
                    layout3.baselineToBottom = -1;
                } else if (i4 != 4) {
                    my1.j(j(i4), "right to ", " undefined");
                } else {
                    layout3 = constraint.layout;
                    layout3.topToBottom = i3;
                    layout3.topToTop = -1;
                    layout3.baselineToBaseline = -1;
                    layout3.baselineToTop = -1;
                    layout3.baselineToBottom = -1;
                }
                layout3.topMargin = i5;
                break;
            case 4:
                if (i4 == 4) {
                    layout4 = constraint.layout;
                    layout4.bottomToBottom = i3;
                    layout4.bottomToTop = -1;
                    layout4.baselineToBaseline = -1;
                    layout4.baselineToTop = -1;
                    layout4.baselineToBottom = -1;
                } else if (i4 != 3) {
                    my1.j(j(i4), "right to ", " undefined");
                } else {
                    layout4 = constraint.layout;
                    layout4.bottomToTop = i3;
                    layout4.bottomToBottom = -1;
                    layout4.baselineToBaseline = -1;
                    layout4.baselineToTop = -1;
                    layout4.baselineToBottom = -1;
                }
                layout4.bottomMargin = i5;
                break;
            case 5:
                if (i4 == 5) {
                    Layout layout7 = constraint.layout;
                    layout7.baselineToBaseline = i3;
                    layout7.bottomToBottom = -1;
                    layout7.bottomToTop = -1;
                    layout7.topToTop = -1;
                    layout7.topToBottom = -1;
                } else if (i4 == 3) {
                    Layout layout8 = constraint.layout;
                    layout8.baselineToTop = i3;
                    layout8.bottomToBottom = -1;
                    layout8.bottomToTop = -1;
                    layout8.topToTop = -1;
                    layout8.topToBottom = -1;
                } else if (i4 != 4) {
                    my1.j(j(i4), "right to ", " undefined");
                } else {
                    Layout layout9 = constraint.layout;
                    layout9.baselineToBottom = i3;
                    layout9.bottomToBottom = -1;
                    layout9.bottomToTop = -1;
                    layout9.topToTop = -1;
                    layout9.topToBottom = -1;
                }
                break;
            case 6:
                if (i4 == 6) {
                    layout5 = constraint.layout;
                    layout5.startToStart = i3;
                    layout5.startToEnd = -1;
                } else if (i4 != 7) {
                    my1.j(j(i4), "right to ", " undefined");
                } else {
                    layout5 = constraint.layout;
                    layout5.startToEnd = i3;
                    layout5.startToStart = -1;
                }
                layout5.startMargin = i5;
                break;
            case 7:
                if (i4 == 7) {
                    layout6 = constraint.layout;
                    layout6.endToEnd = i3;
                    layout6.endToStart = -1;
                } else if (i4 != 6) {
                    my1.j(j(i4), "right to ", " undefined");
                } else {
                    layout6 = constraint.layout;
                    layout6.endToStart = i3;
                    layout6.endToEnd = -1;
                }
                layout6.endMargin = i5;
                break;
            default:
                kq0.k(j(i2), " to ", j(i4), " unknown");
                break;
        }
    }

    public void constrainCircle(int i, int i2, int i3, float f2) {
        Layout layout = e(i).layout;
        layout.circleConstraint = i2;
        layout.circleRadius = i3;
        layout.circleAngle = f2;
    }

    public void constrainDefaultHeight(int i, int i2) {
        e(i).layout.heightDefault = i2;
    }

    public void constrainDefaultWidth(int i, int i2) {
        e(i).layout.widthDefault = i2;
    }

    public void constrainHeight(int i, int i2) {
        e(i).layout.mHeight = i2;
    }

    public void constrainMaxHeight(int i, int i2) {
        e(i).layout.heightMax = i2;
    }

    public void constrainMaxWidth(int i, int i2) {
        e(i).layout.widthMax = i2;
    }

    public void constrainMinHeight(int i, int i2) {
        e(i).layout.heightMin = i2;
    }

    public void constrainMinWidth(int i, int i2) {
        e(i).layout.widthMin = i2;
    }

    public void constrainPercentHeight(int i, float f2) {
        e(i).layout.heightPercent = f2;
    }

    public void constrainPercentWidth(int i, float f2) {
        e(i).layout.widthPercent = f2;
    }

    public void constrainWidth(int i, int i2) {
        e(i).layout.mWidth = i2;
    }

    public void constrainedHeight(int i, boolean z) {
        e(i).layout.constrainedHeight = z;
    }

    public void constrainedWidth(int i, boolean z) {
        e(i).layout.constrainedWidth = z;
    }

    public void create(int i, int i2) {
        Layout layout = e(i).layout;
        layout.mIsGuideline = true;
        layout.orientation = i2;
    }

    public void createBarrier(int i, int i2, int i3, int... iArr) {
        Layout layout = e(i).layout;
        layout.mHelperType = 1;
        layout.mBarrierDirection = i2;
        layout.mBarrierMargin = i3;
        layout.mIsGuideline = false;
        layout.mReferenceIds = iArr;
    }

    public void createHorizontalChainRtl(int i, int i2, int i3, int i4, int[] iArr, float[] fArr, int i5) {
        createHorizontalChain(i, i2, i3, i4, iArr, fArr, i5, 6, 7);
    }

    public void createVerticalChain(int i, int i2, int i3, int i4, int[] iArr, float[] fArr, int i5) {
        if (iArr.length < 2) {
            jj1.h("must have 2 or more widgets in a chain");
            return;
        }
        if (fArr != null && fArr.length != iArr.length) {
            jj1.h("must have 2 or more widgets in a chain");
            return;
        }
        if (fArr != null) {
            e(iArr[0]).layout.verticalWeight = fArr[0];
        }
        e(iArr[0]).layout.verticalChainStyle = i5;
        connect(iArr[0], 3, i, i2, 0);
        for (int i6 = 1; i6 < iArr.length; i6++) {
            int i7 = i6 - 1;
            connect(iArr[i6], 3, iArr[i7], 4, 0);
            connect(iArr[i7], 4, iArr[i6], 3, 0);
            if (fArr != null) {
                e(iArr[i6]).layout.verticalWeight = fArr[i6];
            }
        }
        connect(iArr[iArr.length - 1], 4, i3, i4, 0);
    }

    public void dump(MotionScene motionScene, int... iArr) {
        HashSet hashSet;
        HashMap map = this.e;
        Set setKeySet = map.keySet();
        if (iArr.length != 0) {
            hashSet = new HashSet();
            for (int i : iArr) {
                hashSet.add(Integer.valueOf(i));
            }
        } else {
            hashSet = new HashSet(setKeySet);
        }
        System.out.println(hashSet.size() + " constraints");
        StringBuilder sb = new StringBuilder();
        for (Integer num : (Integer[]) hashSet.toArray(new Integer[0])) {
            Constraint constraint = (Constraint) map.get(num);
            if (constraint != null) {
                sb.append("<Constraint id=");
                sb.append(num);
                sb.append(" \n");
                constraint.layout.dump(motionScene, sb);
                sb.append("/>\n");
            }
        }
        System.out.println(sb.toString());
    }

    public final Constraint e(int i) {
        Integer numValueOf = Integer.valueOf(i);
        HashMap map = this.e;
        if (!map.containsKey(numValueOf)) {
            map.put(Integer.valueOf(i), new Constraint());
        }
        return (Constraint) map.get(Integer.valueOf(i));
    }

    public boolean getApplyElevation(int i) {
        return e(i).transform.applyElevation;
    }

    public Constraint getConstraint(int i) {
        Integer numValueOf = Integer.valueOf(i);
        HashMap map = this.e;
        if (map.containsKey(numValueOf)) {
            return (Constraint) map.get(Integer.valueOf(i));
        }
        return null;
    }

    public HashMap<String, ConstraintAttribute> getCustomAttributeSet() {
        return this.c;
    }

    public int getHeight(int i) {
        return e(i).layout.mHeight;
    }

    public int[] getKnownIds() {
        Integer[] numArr = (Integer[]) this.e.keySet().toArray(new Integer[0]);
        int length = numArr.length;
        int[] iArr = new int[length];
        for (int i = 0; i < length; i++) {
            iArr[i] = numArr[i].intValue();
        }
        return iArr;
    }

    public Constraint getParameters(int i) {
        return e(i);
    }

    public int[] getReferencedIds(int i) {
        int[] iArr = e(i).layout.mReferenceIds;
        return iArr == null ? new int[0] : Arrays.copyOf(iArr, iArr.length);
    }

    public String[] getStateLabels() {
        String[] strArr = this.b;
        return (String[]) Arrays.copyOf(strArr, strArr.length);
    }

    public int getVisibility(int i) {
        return e(i).propertySet.visibility;
    }

    public int getVisibilityMode(int i) {
        return e(i).propertySet.mVisibilityMode;
    }

    public int getWidth(int i) {
        return e(i).layout.mWidth;
    }

    public boolean isForceId() {
        return this.d;
    }

    public boolean isValidateOnParse() {
        return this.a;
    }

    /* JADX WARN: Failed to restore switch over string. Please report as a decompilation issue */
    public void load(Context context, XmlPullParser xmlPullParser) {
        try {
            int eventType = xmlPullParser.getEventType();
            Constraint constraintD = null;
            while (eventType != 1) {
                if (eventType == 0) {
                    xmlPullParser.getName();
                } else if (eventType == 2) {
                    String name = xmlPullParser.getName();
                    switch (name.hashCode()) {
                        case -2025855158:
                            if (!name.equals("Layout")) {
                                continue;
                            } else {
                                if (constraintD == null) {
                                    throw new RuntimeException("XML parser error must be within a Constraint " + xmlPullParser.getLineNumber());
                                }
                                constraintD.layout.a(context, Xml.asAttributeSet(xmlPullParser));
                            }
                            break;
                        case -1984451626:
                            if (!name.equals(TypedValues.MotionType.NAME)) {
                                continue;
                            } else {
                                if (constraintD == null) {
                                    throw new RuntimeException("XML parser error must be within a Constraint " + xmlPullParser.getLineNumber());
                                }
                                constraintD.motion.a(context, Xml.asAttributeSet(xmlPullParser));
                            }
                            break;
                        case -1962203927:
                            if (!name.equals(ViewTransition.CONSTRAINT_OVERRIDE)) {
                                continue;
                            } else {
                                constraintD = d(context, Xml.asAttributeSet(xmlPullParser), true);
                            }
                            break;
                        case -1269513683:
                            if (!name.equals("PropertySet")) {
                                continue;
                            } else {
                                if (constraintD == null) {
                                    throw new RuntimeException("XML parser error must be within a Constraint " + xmlPullParser.getLineNumber());
                                }
                                constraintD.propertySet.a(context, Xml.asAttributeSet(xmlPullParser));
                            }
                            break;
                        case -1238332596:
                            if (!name.equals("Transform")) {
                                continue;
                            } else {
                                if (constraintD == null) {
                                    throw new RuntimeException("XML parser error must be within a Constraint " + xmlPullParser.getLineNumber());
                                }
                                constraintD.transform.a(context, Xml.asAttributeSet(xmlPullParser));
                            }
                            break;
                        case -71750448:
                            if (!name.equals("Guideline")) {
                                continue;
                            } else {
                                constraintD = d(context, Xml.asAttributeSet(xmlPullParser), false);
                                Layout layout = constraintD.layout;
                                layout.mIsGuideline = true;
                                layout.mApply = true;
                            }
                            break;
                        case 366511058:
                            if (!name.equals(ViewTransition.CUSTOM_METHOD)) {
                                continue;
                            }
                            break;
                        case 1331510167:
                            if (!name.equals("Barrier")) {
                                continue;
                            } else {
                                constraintD = d(context, Xml.asAttributeSet(xmlPullParser), false);
                                constraintD.layout.mHelperType = 1;
                            }
                            break;
                        case 1791837707:
                            if (!name.equals(ViewTransition.CUSTOM_ATTRIBUTE)) {
                                continue;
                            }
                            break;
                        case 1803088381:
                            if (!name.equals("Constraint")) {
                                continue;
                            } else {
                                constraintD = d(context, Xml.asAttributeSet(xmlPullParser), false);
                            }
                            break;
                        default:
                            continue;
                    }
                    if (constraintD == null) {
                        throw new RuntimeException("XML parser error must be within a Constraint " + xmlPullParser.getLineNumber());
                    }
                    ConstraintAttribute.parse(context, xmlPullParser, constraintD.mCustomConstraints);
                } else if (eventType == 3) {
                    String lowerCase = xmlPullParser.getName().toLowerCase(Locale.ROOT);
                    switch (lowerCase.hashCode()) {
                        case -2075718416:
                            if (!lowerCase.equals("guideline")) {
                                break;
                            }
                            break;
                        case -190376483:
                            if (!lowerCase.equals("constraint")) {
                            }
                            break;
                        case 426575017:
                            if (!lowerCase.equals("constraintoverride")) {
                            }
                            break;
                        case 2146106725:
                            if (!lowerCase.equals("constraintset")) {
                                continue;
                            } else {
                                return;
                            }
                            break;
                        default:
                            continue;
                    }
                    this.e.put(Integer.valueOf(constraintD.a), constraintD);
                    constraintD = null;
                }
                eventType = xmlPullParser.next();
            }
        } catch (IOException e) {
            Log.e("ConstraintSet", "Error parsing XML resource", e);
        } catch (XmlPullParserException e2) {
            Log.e("ConstraintSet", "Error parsing XML resource", e2);
        }
    }

    public boolean matchesLabels(String... strArr) {
        for (String str : strArr) {
            for (String str2 : this.b) {
                if (str2.equals(str)) {
                }
            }
            return false;
        }
        return true;
    }

    public void parseColorAttributes(Constraint constraint, String str) {
        String[] strArrSplit = str.split(",");
        for (int i = 0; i < strArrSplit.length; i++) {
            String[] strArrSplit2 = strArrSplit[i].split("=");
            if (strArrSplit2.length != 2) {
                Log.w("ConstraintSet", " Unable to parse " + strArrSplit[i]);
            } else {
                constraint.c(strArrSplit2[0], ConstraintAttribute.AttributeType.COLOR_TYPE).setColorValue(Color.parseColor(strArrSplit2[1]));
            }
        }
    }

    public void parseFloatAttributes(Constraint constraint, String str) {
        String[] strArrSplit = str.split(",");
        for (int i = 0; i < strArrSplit.length; i++) {
            String[] strArrSplit2 = strArrSplit[i].split("=");
            if (strArrSplit2.length != 2) {
                Log.w("ConstraintSet", " Unable to parse " + strArrSplit[i]);
            } else {
                constraint.c(strArrSplit2[0], ConstraintAttribute.AttributeType.FLOAT_TYPE).setFloatValue(Float.parseFloat(strArrSplit2[1]));
            }
        }
    }

    public void parseIntAttributes(Constraint constraint, String str) {
        String[] strArrSplit = str.split(",");
        for (int i = 0; i < strArrSplit.length; i++) {
            String[] strArrSplit2 = strArrSplit[i].split("=");
            if (strArrSplit2.length != 2) {
                Log.w("ConstraintSet", " Unable to parse " + strArrSplit[i]);
            } else {
                constraint.c(strArrSplit2[0], ConstraintAttribute.AttributeType.FLOAT_TYPE).setFloatValue(Integer.decode(strArrSplit2[1]).intValue());
            }
        }
    }

    public void parseStringAttributes(Constraint constraint, String str) {
        char[] charArray = str.toCharArray();
        ArrayList arrayList = new ArrayList();
        int i = 0;
        boolean z = false;
        for (int i2 = 0; i2 < charArray.length; i2++) {
            char c = charArray[i2];
            if (c == ',' && !z) {
                arrayList.add(new String(charArray, i, i2 - i));
                i = i2 + 1;
            } else if (c == '\"') {
                z = !z;
            }
        }
        arrayList.add(new String(charArray, i, charArray.length - i));
        String[] strArr = (String[]) arrayList.toArray(new String[arrayList.size()]);
        for (int i3 = 0; i3 < strArr.length; i3++) {
            String[] strArrSplit = strArr[i3].split("=");
            Log.w("ConstraintSet", " Unable to parse " + strArr[i3]);
            constraint.c(strArrSplit[0], ConstraintAttribute.AttributeType.STRING_TYPE).setStringValue(strArrSplit[1]);
        }
    }

    public void readFallback(ConstraintLayout constraintLayout) {
        int childCount = constraintLayout.getChildCount();
        for (int i = 0; i < childCount; i++) {
            View childAt = constraintLayout.getChildAt(i);
            ConstraintLayout.LayoutParams layoutParams = (ConstraintLayout.LayoutParams) childAt.getLayoutParams();
            int id = childAt.getId();
            if (this.d && id == -1) {
                t31.b("All children of ConstraintLayout must have ids to use ConstraintSet");
                return;
            }
            Integer numValueOf = Integer.valueOf(id);
            HashMap map = this.e;
            if (!map.containsKey(numValueOf)) {
                map.put(Integer.valueOf(id), new Constraint());
            }
            Constraint constraint = (Constraint) map.get(Integer.valueOf(id));
            if (constraint != null) {
                if (!constraint.layout.mApply) {
                    constraint.a(id, layoutParams);
                    if (childAt instanceof ConstraintHelper) {
                        constraint.layout.mReferenceIds = ((ConstraintHelper) childAt).getReferencedIds();
                        if (childAt instanceof Barrier) {
                            Barrier barrier = (Barrier) childAt;
                            constraint.layout.mBarrierAllowsGoneWidgets = barrier.getAllowsGoneWidget();
                            constraint.layout.mBarrierDirection = barrier.getType();
                            constraint.layout.mBarrierMargin = barrier.getMargin();
                        }
                    }
                    constraint.layout.mApply = true;
                }
                PropertySet propertySet = constraint.propertySet;
                if (!propertySet.mApply) {
                    propertySet.visibility = childAt.getVisibility();
                    constraint.propertySet.alpha = childAt.getAlpha();
                    constraint.propertySet.mApply = true;
                }
                Transform transform = constraint.transform;
                if (!transform.mApply) {
                    transform.mApply = true;
                    transform.rotation = childAt.getRotation();
                    constraint.transform.rotationX = childAt.getRotationX();
                    constraint.transform.rotationY = childAt.getRotationY();
                    constraint.transform.scaleX = childAt.getScaleX();
                    constraint.transform.scaleY = childAt.getScaleY();
                    float pivotX = childAt.getPivotX();
                    float pivotY = childAt.getPivotY();
                    if (pivotX != 0.0d || pivotY != 0.0d) {
                        Transform transform2 = constraint.transform;
                        transform2.transformPivotX = pivotX;
                        transform2.transformPivotY = pivotY;
                    }
                    constraint.transform.translationX = childAt.getTranslationX();
                    constraint.transform.translationY = childAt.getTranslationY();
                    constraint.transform.translationZ = childAt.getTranslationZ();
                    Transform transform3 = constraint.transform;
                    if (transform3.applyElevation) {
                        transform3.elevation = childAt.getElevation();
                    }
                }
            }
        }
    }

    public void removeAttribute(String str) {
        this.c.remove(str);
    }

    public void removeFromHorizontalChain(int i) {
        Constraint constraint;
        ConstraintSet constraintSet;
        ConstraintSet constraintSet2;
        ConstraintSet constraintSet3;
        Integer numValueOf = Integer.valueOf(i);
        HashMap map = this.e;
        if (!map.containsKey(numValueOf) || (constraint = (Constraint) map.get(Integer.valueOf(i))) == null) {
            return;
        }
        Layout layout = constraint.layout;
        int i2 = layout.leftToRight;
        int i3 = layout.rightToLeft;
        if (i2 != -1 || i3 != -1) {
            if (i2 == -1 || i3 == -1) {
                int i4 = layout.rightToRight;
                if (i4 != -1) {
                    constraintSet = this;
                    constraintSet.connect(i2, 2, i4, 2, 0);
                } else {
                    int i5 = layout.leftToLeft;
                    if (i5 != -1) {
                        connect(i3, 1, i5, 1, 0);
                    }
                    constraintSet = this;
                }
            } else {
                constraintSet = this;
                constraintSet.connect(i2, 2, i3, 1, 0);
                constraintSet.connect(i3, 1, i2, 2, 0);
            }
            constraintSet.clear(i, 1);
            constraintSet.clear(i, 2);
            return;
        }
        int i6 = layout.startToEnd;
        int i7 = layout.endToStart;
        if (i6 == -1 && i7 == -1) {
            constraintSet2 = this;
        } else {
            if (i6 == -1 || i7 == -1) {
                constraintSet2 = this;
                if (i7 != -1) {
                    int i8 = layout.rightToRight;
                    if (i8 != -1) {
                        constraintSet3 = constraintSet2;
                        constraintSet3.connect(i2, 7, i8, 7, 0);
                    } else {
                        int i9 = layout.leftToLeft;
                        if (i9 != -1) {
                            constraintSet2.connect(i7, 6, i9, 6, 0);
                        }
                    }
                }
            } else {
                connect(i6, 7, i7, 6, 0);
                constraintSet3 = this;
                constraintSet3.connect(i7, 6, i2, 7, 0);
            }
            constraintSet2 = constraintSet3;
        }
        constraintSet2.clear(i, 6);
        constraintSet2.clear(i, 7);
    }

    /* JADX WARN: Code duplicated, block: B:11:0x0025  */
    public void removeFromVerticalChain(int i) {
        ConstraintSet constraintSet;
        Integer numValueOf = Integer.valueOf(i);
        HashMap map = this.e;
        if (map.containsKey(numValueOf)) {
            Constraint constraint = (Constraint) map.get(Integer.valueOf(i));
            if (constraint == null) {
                return;
            }
            Layout layout = constraint.layout;
            int i2 = layout.topToBottom;
            int i3 = layout.bottomToTop;
            if (i2 == -1 && i3 == -1) {
                constraintSet = this;
            } else if (i2 == -1 || i3 == -1) {
                int i4 = layout.bottomToBottom;
                if (i4 != -1) {
                    constraintSet = this;
                    constraintSet.connect(i2, 4, i4, 4, 0);
                } else {
                    int i5 = layout.topToTop;
                    if (i5 != -1) {
                        connect(i3, 3, i5, 3, 0);
                    }
                    constraintSet = this;
                }
            } else {
                constraintSet = this;
                constraintSet.connect(i2, 4, i3, 3, 0);
                constraintSet.connect(i3, 3, i2, 4, 0);
            }
        } else {
            constraintSet = this;
        }
        constraintSet.clear(i, 3);
        constraintSet.clear(i, 4);
    }

    public void setAlpha(int i, float f2) {
        e(i).propertySet.alpha = f2;
    }

    public void setApplyElevation(int i, boolean z) {
        e(i).transform.applyElevation = z;
    }

    public void setBarrierType(int i, int i2) {
        e(i).layout.mHelperType = i2;
    }

    public void setColorValue(int i, String str, int i2) {
        e(i).c(str, ConstraintAttribute.AttributeType.COLOR_TYPE).setColorValue(i2);
    }

    public void setDimensionRatio(int i, String str) {
        e(i).layout.dimensionRatio = str;
    }

    public void setEditorAbsoluteX(int i, int i2) {
        e(i).layout.editorAbsoluteX = i2;
    }

    public void setEditorAbsoluteY(int i, int i2) {
        e(i).layout.editorAbsoluteY = i2;
    }

    public void setElevation(int i, float f2) {
        e(i).transform.elevation = f2;
        e(i).transform.applyElevation = true;
    }

    public void setFloatValue(int i, String str, float f2) {
        e(i).c(str, ConstraintAttribute.AttributeType.FLOAT_TYPE).setFloatValue(f2);
    }

    public void setForceId(boolean z) {
        this.d = z;
    }

    public void setGoneMargin(int i, int i2, int i3) {
        Constraint constraintE = e(i);
        switch (i2) {
            case 1:
                constraintE.layout.goneLeftMargin = i3;
                break;
            case 2:
                constraintE.layout.goneRightMargin = i3;
                break;
            case 3:
                constraintE.layout.goneTopMargin = i3;
                break;
            case 4:
                constraintE.layout.goneBottomMargin = i3;
                break;
            case 5:
                constraintE.layout.goneBaselineMargin = i3;
                break;
            case 6:
                constraintE.layout.goneStartMargin = i3;
                break;
            case 7:
                constraintE.layout.goneEndMargin = i3;
                break;
            default:
                jj1.h("unknown constraint");
                break;
        }
    }

    public void setGuidelineBegin(int i, int i2) {
        e(i).layout.guideBegin = i2;
        e(i).layout.guideEnd = -1;
        e(i).layout.guidePercent = -1.0f;
    }

    public void setGuidelineEnd(int i, int i2) {
        e(i).layout.guideEnd = i2;
        e(i).layout.guideBegin = -1;
        e(i).layout.guidePercent = -1.0f;
    }

    public void setGuidelinePercent(int i, float f2) {
        e(i).layout.guidePercent = f2;
        e(i).layout.guideEnd = -1;
        e(i).layout.guideBegin = -1;
    }

    public void setHorizontalBias(int i, float f2) {
        e(i).layout.horizontalBias = f2;
    }

    public void setHorizontalChainStyle(int i, int i2) {
        e(i).layout.horizontalChainStyle = i2;
    }

    public void setHorizontalWeight(int i, float f2) {
        e(i).layout.horizontalWeight = f2;
    }

    public void setIntValue(int i, String str, int i2) {
        e(i).c(str, ConstraintAttribute.AttributeType.INT_TYPE).setIntValue(i2);
    }

    public void setLayoutWrapBehavior(int i, int i2) {
        if (i2 < 0 || i2 > 3) {
            return;
        }
        e(i).layout.mWrapBehavior = i2;
    }

    public void setMargin(int i, int i2, int i3) {
        Constraint constraintE = e(i);
        switch (i2) {
            case 1:
                constraintE.layout.leftMargin = i3;
                break;
            case 2:
                constraintE.layout.rightMargin = i3;
                break;
            case 3:
                constraintE.layout.topMargin = i3;
                break;
            case 4:
                constraintE.layout.bottomMargin = i3;
                break;
            case 5:
                constraintE.layout.baselineMargin = i3;
                break;
            case 6:
                constraintE.layout.startMargin = i3;
                break;
            case 7:
                constraintE.layout.endMargin = i3;
                break;
            default:
                jj1.h("unknown constraint");
                break;
        }
    }

    public void setReferencedIds(int i, int... iArr) {
        e(i).layout.mReferenceIds = iArr;
    }

    public void setRotation(int i, float f2) {
        e(i).transform.rotation = f2;
    }

    public void setRotationX(int i, float f2) {
        e(i).transform.rotationX = f2;
    }

    public void setRotationY(int i, float f2) {
        e(i).transform.rotationY = f2;
    }

    public void setScaleX(int i, float f2) {
        e(i).transform.scaleX = f2;
    }

    public void setScaleY(int i, float f2) {
        e(i).transform.scaleY = f2;
    }

    public void setStateLabels(String str) {
        this.b = str.split(",");
        int i = 0;
        while (true) {
            String[] strArr = this.b;
            if (i >= strArr.length) {
                return;
            }
            strArr[i] = strArr[i].trim();
            i++;
        }
    }

    public void setStateLabelsList(String... strArr) {
        this.b = strArr;
        int i = 0;
        while (true) {
            String[] strArr2 = this.b;
            if (i >= strArr2.length) {
                return;
            }
            strArr2[i] = strArr2[i].trim();
            i++;
        }
    }

    public void setStringValue(int i, String str, String str2) {
        e(i).c(str, ConstraintAttribute.AttributeType.STRING_TYPE).setStringValue(str2);
    }

    public void setTransformPivot(int i, float f2, float f3) {
        Transform transform = e(i).transform;
        transform.transformPivotY = f3;
        transform.transformPivotX = f2;
    }

    public void setTransformPivotX(int i, float f2) {
        e(i).transform.transformPivotX = f2;
    }

    public void setTransformPivotY(int i, float f2) {
        e(i).transform.transformPivotY = f2;
    }

    public void setTranslation(int i, float f2, float f3) {
        Transform transform = e(i).transform;
        transform.translationX = f2;
        transform.translationY = f3;
    }

    public void setTranslationX(int i, float f2) {
        e(i).transform.translationX = f2;
    }

    public void setTranslationY(int i, float f2) {
        e(i).transform.translationY = f2;
    }

    public void setTranslationZ(int i, float f2) {
        e(i).transform.translationZ = f2;
    }

    public void setValidateOnParse(boolean z) {
        this.a = z;
    }

    public void setVerticalBias(int i, float f2) {
        e(i).layout.verticalBias = f2;
    }

    public void setVerticalChainStyle(int i, int i2) {
        e(i).layout.verticalChainStyle = i2;
    }

    public void setVerticalWeight(int i, float f2) {
        e(i).layout.verticalWeight = f2;
    }

    public void setVisibility(int i, int i2) {
        e(i).propertySet.visibility = i2;
    }

    public void setVisibilityMode(int i, int i2) {
        e(i).propertySet.mVisibilityMode = i2;
    }

    public void writeState(Writer writer, ConstraintLayout constraintLayout, int i) throws IOException {
        writer.write("\n---------------------------------------------\n");
        int i2 = i & 1;
        String str = "[";
        HashMap map = this.e;
        if (i2 == 1) {
            d dVar = new d();
            dVar.c = 0;
            dVar.d = new HashMap();
            dVar.a = writer;
            dVar.b = constraintLayout.getContext();
            writer.write("\n<ConstraintSet>\n");
            Iterator it = map.keySet().iterator();
            while (it.hasNext()) {
                Integer num = (Integer) it.next();
                Constraint constraint = (Constraint) map.get(num);
                String strA = dVar.a(num.intValue());
                writer.write("  <Constraint");
                writer.write("\n       android:id=\"" + strA + "\"");
                Layout layout = constraint.layout;
                dVar.b(layout.mWidth, "android:layout_width");
                dVar.b(layout.mHeight, "android:layout_height");
                dVar.g("app:layout_constraintGuide_begin", layout.guideBegin, -1.0f);
                dVar.g("app:layout_constraintGuide_end", layout.guideEnd, -1.0f);
                dVar.g("app:layout_constraintGuide_percent", layout.guidePercent, -1.0f);
                dVar.g("app:layout_constraintHorizontal_bias", layout.horizontalBias, 0.5f);
                dVar.g("app:layout_constraintVertical_bias", layout.verticalBias, 0.5f);
                dVar.h("app:layout_constraintDimensionRatio", layout.dimensionRatio);
                dVar.i(layout.circleConstraint, "app:layout_constraintCircle");
                dVar.g("app:layout_constraintCircleRadius", layout.circleRadius, qf.HUE_RED);
                dVar.g("app:layout_constraintCircleAngle", layout.circleAngle, qf.HUE_RED);
                dVar.g("android:orientation", layout.orientation, -1.0f);
                dVar.g("app:layout_constraintVertical_weight", layout.verticalWeight, -1.0f);
                dVar.g("app:layout_constraintHorizontal_weight", layout.horizontalWeight, -1.0f);
                dVar.g("app:layout_constraintHorizontal_chainStyle", layout.horizontalChainStyle, qf.HUE_RED);
                dVar.g("app:layout_constraintVertical_chainStyle", layout.verticalChainStyle, qf.HUE_RED);
                dVar.g("app:barrierDirection", layout.mBarrierDirection, -1.0f);
                String str2 = str;
                dVar.g("app:barrierMargin", layout.mBarrierMargin, qf.HUE_RED);
                dVar.d(layout.leftMargin, 0, "app:layout_marginLeft");
                dVar.d(layout.goneLeftMargin, Integer.MIN_VALUE, "app:layout_goneMarginLeft");
                dVar.d(layout.rightMargin, 0, "app:layout_marginRight");
                dVar.d(layout.goneRightMargin, Integer.MIN_VALUE, "app:layout_goneMarginRight");
                dVar.d(layout.startMargin, 0, "app:layout_marginStart");
                dVar.d(layout.goneStartMargin, Integer.MIN_VALUE, "app:layout_goneMarginStart");
                dVar.d(layout.endMargin, 0, "app:layout_marginEnd");
                dVar.d(layout.goneEndMargin, Integer.MIN_VALUE, "app:layout_goneMarginEnd");
                dVar.d(layout.topMargin, 0, "app:layout_marginTop");
                dVar.d(layout.goneTopMargin, Integer.MIN_VALUE, "app:layout_goneMarginTop");
                dVar.d(layout.bottomMargin, 0, "app:layout_marginBottom");
                dVar.d(layout.goneBottomMargin, Integer.MIN_VALUE, "app:layout_goneMarginBottom");
                dVar.d(layout.goneBaselineMargin, Integer.MIN_VALUE, "app:goneBaselineMargin");
                dVar.d(layout.baselineMargin, 0, "app:baselineMargin");
                dVar.c("app:layout_constrainedWidth", layout.constrainedWidth, false);
                dVar.c("app:layout_constrainedHeight", layout.constrainedHeight, false);
                dVar.c("app:barrierAllowsGoneWidgets", layout.mBarrierAllowsGoneWidgets, true);
                dVar.g("app:layout_wrapBehaviorInParent", layout.mWrapBehavior, qf.HUE_RED);
                dVar.i(layout.baselineToBaseline, "app:baselineToBaseline");
                dVar.i(layout.baselineToBottom, "app:baselineToBottom");
                dVar.i(layout.baselineToTop, "app:baselineToTop");
                dVar.i(layout.bottomToBottom, "app:layout_constraintBottom_toBottomOf");
                dVar.i(layout.bottomToTop, "app:layout_constraintBottom_toTopOf");
                dVar.i(layout.endToEnd, "app:layout_constraintEnd_toEndOf");
                dVar.i(layout.endToStart, "app:layout_constraintEnd_toStartOf");
                dVar.i(layout.leftToLeft, "app:layout_constraintLeft_toLeftOf");
                dVar.i(layout.leftToRight, "app:layout_constraintLeft_toRightOf");
                dVar.i(layout.rightToLeft, "app:layout_constraintRight_toLeftOf");
                dVar.i(layout.rightToRight, "app:layout_constraintRight_toRightOf");
                dVar.i(layout.startToEnd, "app:layout_constraintStart_toEndOf");
                dVar.i(layout.startToStart, "app:layout_constraintStart_toStartOf");
                dVar.i(layout.topToBottom, "app:layout_constraintTop_toBottomOf");
                dVar.i(layout.topToTop, "app:layout_constraintTop_toTopOf");
                String[] strArr = {"spread", "wrap", "percent"};
                Iterator it2 = it;
                dVar.e("app:layout_constraintHeight_default", layout.heightDefault, strArr, 0);
                dVar.g("app:layout_constraintHeight_percent", layout.heightPercent, 1.0f);
                dVar.d(layout.heightMin, 0, "app:layout_constraintHeight_min");
                dVar.d(layout.heightMax, 0, "app:layout_constraintHeight_max");
                dVar.c("android:layout_constrainedHeight", layout.constrainedHeight, false);
                dVar.e("app:layout_constraintWidth_default", layout.widthDefault, strArr, 0);
                dVar.g("app:layout_constraintWidth_percent", layout.widthPercent, 1.0f);
                dVar.d(layout.widthMin, 0, "app:layout_constraintWidth_min");
                dVar.d(layout.widthMax, 0, "app:layout_constraintWidth_max");
                dVar.c("android:layout_constrainedWidth", layout.constrainedWidth, false);
                dVar.g("app:layout_constraintVertical_weight", layout.verticalWeight, -1.0f);
                dVar.g("app:layout_constraintHorizontal_weight", layout.horizontalWeight, -1.0f);
                dVar.f(layout.horizontalChainStyle, "app:layout_constraintHorizontal_chainStyle");
                dVar.f(layout.verticalChainStyle, "app:layout_constraintVertical_chainStyle");
                dVar.e("app:barrierDirection", layout.mBarrierDirection, new String[]{"left", "right", "top", "bottom", "start", "end"}, -1);
                dVar.h("app:layout_constraintTag", layout.mConstraintTag);
                int[] iArr = layout.mReferenceIds;
                if (iArr != null) {
                    writer.write("\n       'ReferenceIds'");
                    writer.write(":");
                    int i3 = 0;
                    while (i3 < iArr.length) {
                        writer.write((i3 == 0 ? str2 : ", ").concat(dVar.a(iArr[i3])));
                        i3++;
                    }
                    writer.write("],\n");
                }
                writer.write(" />\n");
                it = it2;
                str = str2;
            }
            writer.write("</ConstraintSet>\n");
        } else {
            c cVar = new c();
            cVar.c = 0;
            cVar.d = new HashMap();
            cVar.a = writer;
            cVar.b = constraintLayout.getContext();
            writer.write("\n'ConstraintSet':{\n");
            for (Integer num2 : map.keySet()) {
                Constraint constraint2 = (Constraint) map.get(num2);
                writer.write(cVar.a(num2.intValue()).concat(":{\n"));
                Layout layout2 = constraint2.layout;
                c cVar2 = cVar;
                cVar2.c("height", layout2.mHeight, layout2.heightDefault, layout2.heightPercent, layout2.heightMin, layout2.heightMax);
                cVar2.c("width", layout2.mWidth, layout2.widthDefault, layout2.widthPercent, layout2.widthMin, layout2.widthMax);
                cVar = cVar2;
                cVar.b(layout2.leftToLeft, "'left'", "'left'", layout2.leftMargin);
                cVar.b(layout2.leftToRight, "'left'", "'right'", layout2.leftMargin);
                cVar.b(layout2.rightToLeft, "'right'", "'left'", layout2.rightMargin);
                cVar.b(layout2.rightToRight, "'right'", "'right'", layout2.rightMargin);
                cVar.b(layout2.baselineToBaseline, "'baseline'", "'baseline'", -1);
                cVar.b(layout2.baselineToTop, "'baseline'", "'top'", -1);
                cVar.b(layout2.baselineToBottom, "'baseline'", "'bottom'", -1);
                cVar.b(layout2.topToBottom, "'top'", "'bottom'", layout2.topMargin);
                cVar.b(layout2.topToTop, "'top'", "'top'", layout2.topMargin);
                cVar.b(layout2.bottomToBottom, "'bottom'", "'bottom'", layout2.bottomMargin);
                cVar.b(layout2.bottomToTop, "'bottom'", "'top'", layout2.bottomMargin);
                cVar.b(layout2.startToStart, "'start'", "'start'", layout2.startMargin);
                cVar.b(layout2.startToEnd, "'start'", "'end'", layout2.startMargin);
                cVar.b(layout2.endToStart, "'end'", "'start'", layout2.endMargin);
                cVar.b(layout2.endToEnd, "'end'", "'end'", layout2.endMargin);
                cVar.g("'horizontalBias'", layout2.horizontalBias);
                cVar.g("'verticalBias'", layout2.verticalBias);
                int i4 = layout2.circleConstraint;
                float f2 = layout2.circleAngle;
                int i5 = layout2.circleRadius;
                if (i4 != -1) {
                    writer.write("       circle");
                    writer.write(":[");
                    writer.write(cVar.a(i4));
                    writer.write(", " + f2);
                    writer.write(i5 + "]");
                }
                int i6 = layout2.orientation;
                int i7 = layout2.guideBegin;
                int i8 = layout2.guideEnd;
                float f3 = layout2.guidePercent;
                cVar.d(i6, "'orientation'");
                cVar.d(i7, "'guideBegin'");
                cVar.d(i8, "'guideEnd'");
                cVar.e("'guidePercent'", f3);
                cVar.f("'dimensionRatio'", layout2.dimensionRatio);
                cVar.d(layout2.mBarrierMargin, "'barrierMargin'");
                cVar.d(layout2.mHelperType, "'type'");
                cVar.f("'ReferenceId'", layout2.mReferenceIdString);
                boolean z = layout2.mBarrierAllowsGoneWidgets;
                if (!z) {
                    writer.write("       'mBarrierAllowsGoneWidgets'");
                    writer.write(": " + z);
                    writer.write(",\n");
                }
                cVar.d(layout2.mWrapBehavior, "'WrapBehavior'");
                cVar.e("'verticalWeight'", layout2.verticalWeight);
                cVar.e("'horizontalWeight'", layout2.horizontalWeight);
                cVar.d(layout2.horizontalChainStyle, "'horizontalChainStyle'");
                cVar.d(layout2.verticalChainStyle, "'verticalChainStyle'");
                cVar.d(layout2.mBarrierDirection, "'barrierDirection'");
                int[] iArr2 = layout2.mReferenceIds;
                if (iArr2 != null) {
                    writer.write("       'ReferenceIds'");
                    writer.write(": ");
                    int i9 = 0;
                    while (i9 < iArr2.length) {
                        writer.write((i9 == 0 ? "[" : ", ").concat(cVar.a(iArr2[i9])));
                        i9++;
                    }
                    writer.write("],\n");
                }
                writer.write("}\n");
            }
            writer.write("}\n");
        }
        writer.write("\n---------------------------------------------\n");
    }

    public void centerHorizontally(int i, int i2, int i3, int i4, int i5, int i6, int i7, float f2) {
        connect(i, 1, i2, i3, i4);
        connect(i, 2, i5, i6, i7);
        Constraint constraint = (Constraint) this.e.get(Integer.valueOf(i));
        if (constraint != null) {
            constraint.layout.horizontalBias = f2;
        }
    }

    public void centerHorizontallyRtl(int i, int i2, int i3, int i4, int i5, int i6, int i7, float f2) {
        connect(i, 6, i2, i3, i4);
        connect(i, 7, i5, i6, i7);
        Constraint constraint = (Constraint) this.e.get(Integer.valueOf(i));
        if (constraint != null) {
            constraint.layout.horizontalBias = f2;
        }
    }

    public void centerVertically(int i, int i2, int i3, int i4, int i5, int i6, int i7, float f2) {
        connect(i, 3, i2, i3, i4);
        connect(i, 4, i5, i6, i7);
        Constraint constraint = (Constraint) this.e.get(Integer.valueOf(i));
        if (constraint != null) {
            constraint.layout.verticalBias = f2;
        }
    }

    public void createHorizontalChain(int i, int i2, int i3, int i4, int[] iArr, float[] fArr, int i5) {
        createHorizontalChain(i, i2, i3, i4, iArr, fArr, i5, 1, 2);
    }

    public void clear(int i) {
        this.e.remove(Integer.valueOf(i));
    }

    public void clone(ConstraintSet constraintSet) {
        HashMap map = this.e;
        map.clear();
        for (Integer num : constraintSet.e.keySet()) {
            Constraint constraint = (Constraint) constraintSet.e.get(num);
            if (constraint != null) {
                map.put(num, constraint.m5clone());
            }
        }
    }

    public void clone(Context context, int i) {
        clone((ConstraintLayout) LayoutInflater.from(context).inflate(i, (ViewGroup) null));
    }

    public void clone(Constraints constraints) {
        int childCount = constraints.getChildCount();
        HashMap map = this.e;
        map.clear();
        for (int i = 0; i < childCount; i++) {
            View childAt = constraints.getChildAt(i);
            Constraints.LayoutParams layoutParams = (Constraints.LayoutParams) childAt.getLayoutParams();
            int id = childAt.getId();
            if (this.d && id == -1) {
                t31.b("All children of ConstraintLayout must have ids to use ConstraintSet");
                return;
            }
            if (!map.containsKey(Integer.valueOf(id))) {
                map.put(Integer.valueOf(id), new Constraint());
            }
            Constraint constraint = (Constraint) map.get(Integer.valueOf(id));
            if (constraint != null) {
                if (childAt instanceof ConstraintHelper) {
                    ConstraintHelper constraintHelper = (ConstraintHelper) childAt;
                    constraint.b(id, layoutParams);
                    if (constraintHelper instanceof Barrier) {
                        Layout layout = constraint.layout;
                        layout.mHelperType = 1;
                        Barrier barrier = (Barrier) constraintHelper;
                        layout.mBarrierDirection = barrier.getType();
                        constraint.layout.mReferenceIds = barrier.getReferencedIds();
                        constraint.layout.mBarrierMargin = barrier.getMargin();
                    }
                }
                constraint.b(id, layoutParams);
            }
        }
    }

    public void readFallback(ConstraintSet constraintSet) {
        for (Integer num : constraintSet.e.keySet()) {
            num.intValue();
            Constraint constraint = (Constraint) constraintSet.e.get(num);
            HashMap map = this.e;
            if (!map.containsKey(num)) {
                map.put(num, new Constraint());
            }
            Constraint constraint2 = (Constraint) map.get(num);
            if (constraint2 != null) {
                Layout layout = constraint2.layout;
                if (!layout.mApply) {
                    layout.copyFrom(constraint.layout);
                }
                PropertySet propertySet = constraint2.propertySet;
                if (!propertySet.mApply) {
                    propertySet.copyFrom(constraint.propertySet);
                }
                Transform transform = constraint2.transform;
                if (!transform.mApply) {
                    transform.copyFrom(constraint.transform);
                }
                Motion motion = constraint2.motion;
                if (!motion.mApply) {
                    motion.copyFrom(constraint.motion);
                }
                for (String str : constraint.mCustomConstraints.keySet()) {
                    if (!constraint2.mCustomConstraints.containsKey(str)) {
                        constraint2.mCustomConstraints.put(str, constraint.mCustomConstraints.get(str));
                    }
                }
            }
        }
    }

    public void connect(int i, int i2, int i3, int i4) {
        Integer numValueOf = Integer.valueOf(i);
        HashMap map = this.e;
        if (!map.containsKey(numValueOf)) {
            map.put(Integer.valueOf(i), new Constraint());
        }
        Constraint constraint = (Constraint) map.get(Integer.valueOf(i));
        if (constraint == null) {
        }
        switch (i2) {
            case 1:
                if (i4 == 1) {
                    Layout layout = constraint.layout;
                    layout.leftToLeft = i3;
                    layout.leftToRight = -1;
                } else if (i4 == 2) {
                    Layout layout2 = constraint.layout;
                    layout2.leftToRight = i3;
                    layout2.leftToLeft = -1;
                } else {
                    my1.j(j(i4), "left to ", " undefined");
                }
                break;
            case 2:
                if (i4 == 1) {
                    Layout layout3 = constraint.layout;
                    layout3.rightToLeft = i3;
                    layout3.rightToRight = -1;
                } else if (i4 != 2) {
                    my1.j(j(i4), "right to ", " undefined");
                } else {
                    Layout layout4 = constraint.layout;
                    layout4.rightToRight = i3;
                    layout4.rightToLeft = -1;
                }
                break;
            case 3:
                if (i4 == 3) {
                    Layout layout5 = constraint.layout;
                    layout5.topToTop = i3;
                    layout5.topToBottom = -1;
                    layout5.baselineToBaseline = -1;
                    layout5.baselineToTop = -1;
                    layout5.baselineToBottom = -1;
                } else if (i4 != 4) {
                    my1.j(j(i4), "right to ", " undefined");
                } else {
                    Layout layout6 = constraint.layout;
                    layout6.topToBottom = i3;
                    layout6.topToTop = -1;
                    layout6.baselineToBaseline = -1;
                    layout6.baselineToTop = -1;
                    layout6.baselineToBottom = -1;
                }
                break;
            case 4:
                if (i4 == 4) {
                    Layout layout7 = constraint.layout;
                    layout7.bottomToBottom = i3;
                    layout7.bottomToTop = -1;
                    layout7.baselineToBaseline = -1;
                    layout7.baselineToTop = -1;
                    layout7.baselineToBottom = -1;
                } else if (i4 != 3) {
                    my1.j(j(i4), "right to ", " undefined");
                } else {
                    Layout layout8 = constraint.layout;
                    layout8.bottomToTop = i3;
                    layout8.bottomToBottom = -1;
                    layout8.baselineToBaseline = -1;
                    layout8.baselineToTop = -1;
                    layout8.baselineToBottom = -1;
                }
                break;
            case 5:
                if (i4 == 5) {
                    Layout layout9 = constraint.layout;
                    layout9.baselineToBaseline = i3;
                    layout9.bottomToBottom = -1;
                    layout9.bottomToTop = -1;
                    layout9.topToTop = -1;
                    layout9.topToBottom = -1;
                } else if (i4 == 3) {
                    Layout layout10 = constraint.layout;
                    layout10.baselineToTop = i3;
                    layout10.bottomToBottom = -1;
                    layout10.bottomToTop = -1;
                    layout10.topToTop = -1;
                    layout10.topToBottom = -1;
                } else if (i4 != 4) {
                    my1.j(j(i4), "right to ", " undefined");
                } else {
                    Layout layout11 = constraint.layout;
                    layout11.baselineToBottom = i3;
                    layout11.bottomToBottom = -1;
                    layout11.bottomToTop = -1;
                    layout11.topToTop = -1;
                    layout11.topToBottom = -1;
                }
                break;
            case 6:
                if (i4 == 6) {
                    Layout layout12 = constraint.layout;
                    layout12.startToStart = i3;
                    layout12.startToEnd = -1;
                } else if (i4 != 7) {
                    my1.j(j(i4), "right to ", " undefined");
                } else {
                    Layout layout13 = constraint.layout;
                    layout13.startToEnd = i3;
                    layout13.startToStart = -1;
                }
                break;
            case 7:
                if (i4 == 7) {
                    Layout layout14 = constraint.layout;
                    layout14.endToEnd = i3;
                    layout14.endToStart = -1;
                } else if (i4 != 6) {
                    my1.j(j(i4), "right to ", " undefined");
                } else {
                    Layout layout15 = constraint.layout;
                    layout15.endToStart = i3;
                    layout15.endToEnd = -1;
                }
                break;
            default:
                kq0.k(j(i2), " to ", j(i4), " unknown");
                break;
        }
    }

    public void load(Context context, int i) {
        XmlResourceParser xml = context.getResources().getXml(i);
        try {
            for (int eventType = xml.getEventType(); eventType != 1; eventType = xml.next()) {
                if (eventType == 2) {
                    String name = xml.getName();
                    Constraint constraintD = d(context, Xml.asAttributeSet(xml), false);
                    if (name.equalsIgnoreCase("Guideline")) {
                        constraintD.layout.mIsGuideline = true;
                    }
                    this.e.put(Integer.valueOf(constraintD.a), constraintD);
                }
            }
        } catch (IOException e) {
            Log.e("ConstraintSet", "Error parsing resource: " + i, e);
        } catch (XmlPullParserException e2) {
            Log.e("ConstraintSet", "Error parsing resource: " + i, e2);
        }
    }
}
