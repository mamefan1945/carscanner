package androidx.transition;

import android.animation.Animator;
import android.content.Context;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.graphics.Bitmap;
import android.graphics.Canvas;
import android.graphics.Matrix;
import android.graphics.Picture;
import android.graphics.RectF;
import android.util.AttributeSet;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;
import androidx.core.view.ViewCompat;
import defpackage.a52;
import defpackage.ae2;
import defpackage.e72;
import defpackage.jj1;
import defpackage.l2;
import defpackage.mg1;
import defpackage.qf;
import defpackage.ud2;
import defpackage.wm3;
import defpackage.xd2;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class Visibility extends Transition {
    public static final int MODE_IN = 1;
    public static final int MODE_OUT = 2;
    public static final String[] Q = {"android:visibility:visibility", "android:visibility:parent"};
    public int P;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Retention(RetentionPolicy.SOURCE)
    public @interface Mode {
    }

    public Visibility(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.P = 3;
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, wm3.e);
        int iB = e72.b(typedArrayObtainStyledAttributes, (XmlResourceParser) attributeSet, "transitionVisibilityMode", 0, 0);
        typedArrayObtainStyledAttributes.recycle();
        if (iB != 0) {
            setMode(iB);
        }
    }

    public static void q(TransitionValues transitionValues) {
        transitionValues.values.put("android:visibility:visibility", Integer.valueOf(transitionValues.view.getVisibility()));
        transitionValues.values.put("android:visibility:parent", transitionValues.view.getParent());
        int[] iArr = new int[2];
        transitionValues.view.getLocationOnScreen(iArr);
        transitionValues.values.put("android:visibility:screenLocation", iArr);
    }

    public static ae2 r(TransitionValues transitionValues, TransitionValues transitionValues2) {
        ae2 ae2Var = new ae2();
        ae2Var.a = false;
        ae2Var.b = false;
        if (transitionValues == null || !transitionValues.values.containsKey("android:visibility:visibility")) {
            ae2Var.c = -1;
            ae2Var.e = null;
        } else {
            ae2Var.c = ((Integer) transitionValues.values.get("android:visibility:visibility")).intValue();
            ae2Var.e = (ViewGroup) transitionValues.values.get("android:visibility:parent");
        }
        if (transitionValues2 == null || !transitionValues2.values.containsKey("android:visibility:visibility")) {
            ae2Var.d = -1;
            ae2Var.f = null;
        } else {
            ae2Var.d = ((Integer) transitionValues2.values.get("android:visibility:visibility")).intValue();
            ae2Var.f = (ViewGroup) transitionValues2.values.get("android:visibility:parent");
        }
        if (transitionValues != null && transitionValues2 != null) {
            int i = ae2Var.c;
            int i2 = ae2Var.d;
            if (i != i2 || ae2Var.e != ae2Var.f) {
                if (i != i2) {
                    if (i == 0) {
                        ae2Var.b = false;
                        ae2Var.a = true;
                        return ae2Var;
                    }
                    if (i2 == 0) {
                        ae2Var.b = true;
                        ae2Var.a = true;
                        return ae2Var;
                    }
                } else {
                    if (ae2Var.f == null) {
                        ae2Var.b = false;
                        ae2Var.a = true;
                        return ae2Var;
                    }
                    if (ae2Var.e == null) {
                        ae2Var.b = true;
                        ae2Var.a = true;
                        return ae2Var;
                    }
                }
            }
        } else {
            if (transitionValues == null && ae2Var.d == 0) {
                ae2Var.b = true;
                ae2Var.a = true;
                return ae2Var;
            }
            if (transitionValues2 == null && ae2Var.c == 0) {
                ae2Var.b = false;
                ae2Var.a = true;
            }
        }
        return ae2Var;
    }

    @Override // androidx.transition.Transition
    public void captureEndValues(TransitionValues transitionValues) {
        q(transitionValues);
    }

    @Override // androidx.transition.Transition
    public void captureStartValues(TransitionValues transitionValues) {
        q(transitionValues);
    }

    @Override // androidx.transition.Transition
    public final Animator createAnimator(ViewGroup viewGroup, TransitionValues transitionValues, TransitionValues transitionValues2) {
        ae2 ae2VarR = r(transitionValues, transitionValues2);
        if (!ae2VarR.a) {
            return null;
        }
        if (ae2VarR.e == null && ae2VarR.f == null) {
            return null;
        }
        boolean z = ae2VarR.b;
        int i = ae2VarR.c;
        int i2 = ae2VarR.d;
        return z ? onAppear(viewGroup, transitionValues, i, transitionValues2, i2) : onDisappear(viewGroup, transitionValues, i, transitionValues2, i2);
    }

    public int getMode() {
        return this.P;
    }

    @Override // androidx.transition.Transition
    public final String[] getTransitionProperties() {
        return Q;
    }

    @Override // androidx.transition.Transition
    public final boolean isTransitionRequired(TransitionValues transitionValues, TransitionValues transitionValues2) {
        if (transitionValues == null && transitionValues2 == null) {
            return false;
        }
        if (transitionValues != null && transitionValues2 != null && transitionValues2.values.containsKey("android:visibility:visibility") != transitionValues.values.containsKey("android:visibility:visibility")) {
            return false;
        }
        ae2 ae2VarR = r(transitionValues, transitionValues2);
        if (ae2VarR.a) {
            return ae2VarR.c == 0 || ae2VarR.d == 0;
        }
        return false;
    }

    public boolean isVisible(TransitionValues transitionValues) {
        if (transitionValues == null) {
            return false;
        }
        return ((Integer) transitionValues.values.get("android:visibility:visibility")).intValue() == 0 && ((View) transitionValues.values.get("android:visibility:parent")) != null;
    }

    public Animator onAppear(ViewGroup viewGroup, TransitionValues transitionValues, int i, TransitionValues transitionValues2, int i2) {
        if ((this.P & 1) != 1 || transitionValues2 == null) {
            return null;
        }
        if (transitionValues == null) {
            View view = (View) transitionValues2.view.getParent();
            if (r(h(view, false), getTransitionValues(view, false)).a) {
                return null;
            }
        }
        return onAppear(viewGroup, transitionValues2.view, transitionValues, transitionValues2);
    }

    /* JADX WARN: Code duplicated, block: B:24:0x0048  */
    /* JADX WARN: Code duplicated, block: B:57:0x0194  */
    /* JADX WARN: Code duplicated, block: B:69:0x01d4  */
    public Animator onDisappear(ViewGroup viewGroup, TransitionValues transitionValues, int i, TransitionValues transitionValues2, int i2) {
        View view;
        boolean z;
        int i3;
        char c;
        Animator animator;
        int i4;
        View view2;
        ViewGroup viewGroup2;
        int i5;
        Bitmap bitmapCreateBitmap;
        if ((this.P & 2) != 2 || transitionValues == null) {
            return null;
        }
        View view3 = transitionValues.view;
        View view4 = transitionValues2 != null ? transitionValues2.view : null;
        int i6 = mg1.save_overlay_view;
        View view5 = (View) view3.getTag(i6);
        int i7 = 1;
        if (view5 != null) {
            i3 = i6;
            c = 1;
            animator = null;
            view2 = null;
            i4 = 0;
        } else {
            if (view4 == null || view4.getParent() == null) {
                if (view4 != null) {
                    view = null;
                    z = false;
                } else {
                    z = true;
                    view4 = null;
                    view = null;
                }
            } else if (i2 == 4 || view3 == view4) {
                view = view4;
                view4 = null;
                z = false;
            } else {
                z = true;
                view4 = null;
                view = null;
            }
            if (z) {
                if (view3.getParent() == null) {
                    i3 = i6;
                    view = view;
                    c = 1;
                    animator = null;
                    i4 = 0;
                } else {
                    if (view3.getParent() instanceof View) {
                        View view6 = (View) view3.getParent();
                        if (r(getTransitionValues(view6, true), h(view6, true)).a) {
                            i3 = i6;
                            view = view;
                            c = 1;
                            animator = null;
                            i4 = 0;
                            int id = view6.getId();
                            if (view6.getParent() != null || id == -1 || viewGroup.findViewById(id) == null || !this.w) {
                            }
                        } else {
                            boolean z2 = a52.a;
                            Matrix matrix = new Matrix();
                            matrix.setTranslate(-view6.getScrollX(), -view6.getScrollY());
                            xd2 xd2Var = ud2.a;
                            xd2Var.t(view3, matrix);
                            xd2Var.u(viewGroup, matrix);
                            animator = null;
                            RectF rectF = new RectF(qf.HUE_RED, qf.HUE_RED, view3.getWidth(), view3.getHeight());
                            matrix.mapRect(rectF);
                            int iRound = Math.round(rectF.left);
                            int iRound2 = Math.round(rectF.top);
                            int iRound3 = Math.round(rectF.right);
                            c = 1;
                            int iRound4 = Math.round(rectF.bottom);
                            i4 = 0;
                            ImageView imageView = new ImageView(view3.getContext());
                            imageView.setScaleType(ImageView.ScaleType.CENTER_CROP);
                            boolean zIsAttachedToWindow = view3.isAttachedToWindow();
                            boolean z3 = viewGroup != null && viewGroup.isAttachedToWindow();
                            if (zIsAttachedToWindow) {
                                viewGroup2 = null;
                                i5 = 0;
                            } else {
                                if (z3) {
                                    viewGroup2 = (ViewGroup) view3.getParent();
                                    int iIndexOfChild = viewGroup2.indexOfChild(view3);
                                    ViewCompat.addOverlayView(viewGroup, view3);
                                    i5 = iIndexOfChild;
                                } else {
                                    bitmapCreateBitmap = null;
                                    i3 = i6;
                                    view = view;
                                }
                                if (bitmapCreateBitmap != null) {
                                    imageView.setImageBitmap(bitmapCreateBitmap);
                                }
                                imageView.measure(View.MeasureSpec.makeMeasureSpec(iRound3 - iRound, BasicMeasure.EXACTLY), View.MeasureSpec.makeMeasureSpec(iRound4 - iRound2, BasicMeasure.EXACTLY));
                                imageView.layout(iRound, iRound2, iRound3, iRound4);
                                view5 = imageView;
                            }
                            int iRound5 = Math.round(rectF.width());
                            i3 = i6;
                            int iRound6 = Math.round(rectF.height());
                            if (iRound5 <= 0 || iRound6 <= 0) {
                                bitmapCreateBitmap = null;
                            } else {
                                float fMin = Math.min(1.0f, 1048576.0f / (iRound5 * iRound6));
                                int iRound7 = Math.round(iRound5 * fMin);
                                int iRound8 = Math.round(iRound6 * fMin);
                                matrix.postTranslate(-rectF.left, -rectF.top);
                                matrix.postScale(fMin, fMin);
                                if (a52.a) {
                                    Picture picture = new Picture();
                                    Canvas canvasBeginRecording = picture.beginRecording(iRound7, iRound8);
                                    canvasBeginRecording.concat(matrix);
                                    view3.draw(canvasBeginRecording);
                                    picture.endRecording();
                                    bitmapCreateBitmap = l2.d(picture);
                                } else {
                                    bitmapCreateBitmap = Bitmap.createBitmap(iRound7, iRound8, Bitmap.Config.ARGB_8888);
                                    Canvas canvas = new Canvas(bitmapCreateBitmap);
                                    canvas.concat(matrix);
                                    view3.draw(canvas);
                                }
                            }
                            if (!zIsAttachedToWindow) {
                                viewGroup.getOverlay().remove(view3);
                                viewGroup2.addView(view3, i5);
                            }
                            if (bitmapCreateBitmap != null) {
                                imageView.setImageBitmap(bitmapCreateBitmap);
                            }
                            imageView.measure(View.MeasureSpec.makeMeasureSpec(iRound3 - iRound, BasicMeasure.EXACTLY), View.MeasureSpec.makeMeasureSpec(iRound4 - iRound2, BasicMeasure.EXACTLY));
                            imageView.layout(iRound, iRound2, iRound3, iRound4);
                            view5 = imageView;
                        }
                    } else {
                        i3 = i6;
                        view = view;
                        c = 1;
                        animator = null;
                        i4 = 0;
                    }
                    view5 = view4;
                }
                view5 = view3;
            } else {
                i3 = i6;
                view = view;
                c = 1;
                animator = null;
                i4 = 0;
                view5 = view4;
            }
            i7 = i4;
            view2 = view;
        }
        if (view5 == null) {
            if (view2 == null) {
                return animator;
            }
            int visibility = view2.getVisibility();
            ud2.c(i4, view2);
            Animator animatorOnDisappear = onDisappear(viewGroup, view2, transitionValues, transitionValues2);
            if (animatorOnDisappear == null) {
                ud2.c(visibility, view2);
                return animatorOnDisappear;
            }
            s sVar = new s(view2, i2);
            animatorOnDisappear.addListener(sVar);
            getRootTransition().addListener(sVar);
            return animatorOnDisappear;
        }
        if (i7 == 0) {
            int[] iArr = (int[]) transitionValues.values.get("android:visibility:screenLocation");
            int i8 = iArr[i4];
            int i9 = iArr[c];
            int[] iArr2 = new int[2];
            viewGroup.getLocationOnScreen(iArr2);
            view5.offsetLeftAndRight((i8 - iArr2[i4]) - view5.getLeft());
            view5.offsetTopAndBottom((i9 - iArr2[c]) - view5.getTop());
            ViewCompat.addOverlayView(viewGroup, view5);
        }
        Animator animatorOnDisappear2 = onDisappear(viewGroup, view5, transitionValues, transitionValues2);
        if (i7 == 0) {
            if (animatorOnDisappear2 == null) {
                viewGroup.getOverlay().remove(view5);
                return animatorOnDisappear2;
            }
            view3.setTag(i3, view5);
            t tVar = new t(this, viewGroup, view5, view3);
            animatorOnDisappear2.addListener(tVar);
            animatorOnDisappear2.addPauseListener(tVar);
            getRootTransition().addListener(tVar);
        }
        return animatorOnDisappear2;
    }

    public void setMode(int i) {
        if ((i & (-4)) == 0) {
            this.P = i;
        } else {
            jj1.h("Only MODE_IN and MODE_OUT flags are allowed");
        }
    }

    public Visibility() {
        this.P = 3;
    }

    public Animator onAppear(ViewGroup viewGroup, View view, TransitionValues transitionValues, TransitionValues transitionValues2) {
        return null;
    }

    public Animator onDisappear(ViewGroup viewGroup, View view, TransitionValues transitionValues, TransitionValues transitionValues2) {
        return null;
    }
}
