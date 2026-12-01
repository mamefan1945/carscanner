package androidx.constraintlayout.motion.widget;

import android.graphics.RectF;
import android.util.Log;
import android.util.Pair;
import android.view.View;
import android.view.ViewGroup;
import androidx.constraintlayout.core.motion.utils.SplineSet;
import androidx.constraintlayout.widget.ConstraintSet;
import defpackage.aq0;
import defpackage.qf;
import defpackage.w11;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class DesignTool {
    public static final HashMap f;
    public static final HashMap g;
    public final MotionLayout a;
    public String b = null;
    public String c = null;
    public int d = -1;
    public int e = -1;

    static {
        HashMap map = new HashMap();
        f = map;
        HashMap map2 = new HashMap();
        g = map2;
        map.put(Pair.create(4, 4), "layout_constraintBottom_toBottomOf");
        map.put(Pair.create(4, 3), "layout_constraintBottom_toTopOf");
        map.put(Pair.create(3, 4), "layout_constraintTop_toBottomOf");
        map.put(Pair.create(3, 3), "layout_constraintTop_toTopOf");
        map.put(Pair.create(6, 6), "layout_constraintStart_toStartOf");
        map.put(Pair.create(6, 7), "layout_constraintStart_toEndOf");
        map.put(Pair.create(7, 6), "layout_constraintEnd_toStartOf");
        map.put(Pair.create(7, 7), "layout_constraintEnd_toEndOf");
        map.put(Pair.create(1, 1), "layout_constraintLeft_toLeftOf");
        map.put(Pair.create(1, 2), "layout_constraintLeft_toRightOf");
        map.put(Pair.create(2, 2), "layout_constraintRight_toRightOf");
        map.put(Pair.create(2, 1), "layout_constraintRight_toLeftOf");
        map.put(Pair.create(5, 5), "layout_constraintBaseline_toBaselineOf");
        map2.put("layout_constraintBottom_toBottomOf", "layout_marginBottom");
        map2.put("layout_constraintBottom_toTopOf", "layout_marginBottom");
        map2.put("layout_constraintTop_toBottomOf", "layout_marginTop");
        map2.put("layout_constraintTop_toTopOf", "layout_marginTop");
        map2.put("layout_constraintStart_toStartOf", "layout_marginStart");
        map2.put("layout_constraintStart_toEndOf", "layout_marginStart");
        map2.put("layout_constraintEnd_toStartOf", "layout_marginEnd");
        map2.put("layout_constraintEnd_toEndOf", "layout_marginEnd");
        map2.put("layout_constraintLeft_toLeftOf", "layout_marginLeft");
        map2.put("layout_constraintLeft_toRightOf", "layout_marginLeft");
        map2.put("layout_constraintRight_toRightOf", "layout_marginRight");
        map2.put("layout_constraintRight_toLeftOf", "layout_marginRight");
    }

    public DesignTool(MotionLayout motionLayout) {
        this.a = motionLayout;
    }

    public static void a(int i, ConstraintSet constraintSet, View view, HashMap map, int i2, int i3) {
        String str = (String) f.get(Pair.create(Integer.valueOf(i2), Integer.valueOf(i3)));
        String str2 = (String) map.get(str);
        if (str2 != null) {
            String str3 = (String) g.get(str);
            constraintSet.connect(view.getId(), i2, Integer.parseInt(str2), i3, str3 != null ? b(i, (String) map.get(str3)) : 0);
        }
    }

    public static int b(int i, String str) {
        int iIndexOf;
        if (str == null || (iIndexOf = str.indexOf(100)) == -1) {
            return 0;
        }
        return (int) ((Integer.valueOf(str.substring(0, iIndexOf)).intValue() * i) / 160.0f);
    }

    public static void c(ConstraintSet constraintSet, View view, HashMap map, int i) {
        String str = (String) map.get(i == 1 ? "layout_constraintVertical_bias" : "layout_constraintHorizontal_bias");
        if (str != null) {
            if (i == 0) {
                constraintSet.setHorizontalBias(view.getId(), Float.parseFloat(str));
            } else if (i == 1) {
                constraintSet.setVerticalBias(view.getId(), Float.parseFloat(str));
            }
        }
    }

    public static void d(int i, ConstraintSet constraintSet, View view, HashMap map, int i2) {
        String str = (String) map.get(i2 == 1 ? "layout_height" : "layout_width");
        if (str != null) {
            int iB = !str.equalsIgnoreCase("wrap_content") ? b(i, str) : -2;
            if (i2 == 0) {
                constraintSet.constrainWidth(view.getId(), iB);
            } else {
                constraintSet.constrainHeight(view.getId(), iB);
            }
        }
    }

    public int designAccess(int i, String str, Object obj, float[] fArr, int i2, float[] fArr2, int i3) {
        MotionController motionController;
        View view = (View) obj;
        MotionLayout motionLayout = this.a;
        if (i == 0) {
            motionController = null;
        } else if (motionLayout.r == null || view == null || (motionController = (MotionController) motionLayout.B.get(view)) == null) {
            return -1;
        }
        if (i == 0) {
            return 1;
        }
        if (i == 1) {
            int duration = motionLayout.r.getDuration() / 16;
            motionController.b(fArr2, duration);
            return duration;
        }
        if (i == 2) {
            int duration2 = motionLayout.r.getDuration() / 16;
            motionController.a(null, fArr2);
            return duration2;
        }
        if (i != 3) {
            return -1;
        }
        motionLayout.r.getDuration();
        SplineSet splineSet = (SplineSet) motionController.y.get(str);
        if (splineSet == null) {
            return -1;
        }
        for (int i4 = 0; i4 < fArr2.length; i4++) {
            fArr2[i4] = splineSet.get(i4 / (fArr2.length - 1));
        }
        return fArr2.length;
    }

    public void disableAutoTransition(boolean z) {
        MotionScene motionScene = this.a.r;
        if (motionScene == null) {
            return;
        }
        motionScene.disableAutoTransition(z);
    }

    public void dumpConstraintSet(String str) {
        MotionLayout motionLayout = this.a;
        MotionScene motionScene = motionLayout.r;
        if (motionScene == null) {
            motionScene = null;
            motionLayout.r = null;
        }
        int iLookUpConstraintId = motionScene == null ? 0 : motionScene.lookUpConstraintId(str);
        System.out.println(" dumping  " + str + " (" + iLookUpConstraintId + ")");
        try {
            motionLayout.r.getConstraintSet(iLookUpConstraintId).dump(motionLayout.r, new int[0]);
        } catch (Exception e) {
            Log.e("DesignTool", "Error while dumping: " + str + " (" + iLookUpConstraintId + ")", e);
        }
    }

    public int getAnimationKeyFrames(Object obj, float[] fArr) {
        MotionLayout motionLayout = this.a;
        MotionScene motionScene = motionLayout.r;
        if (motionScene == null) {
            return -1;
        }
        int duration = motionScene.getDuration() / 16;
        MotionController motionController = (MotionController) motionLayout.B.get(obj);
        if (motionController == null) {
            return 0;
        }
        motionController.a(null, fArr);
        return duration;
    }

    public int getAnimationPath(Object obj, float[] fArr, int i) {
        MotionLayout motionLayout = this.a;
        if (motionLayout.r == null) {
            return -1;
        }
        MotionController motionController = (MotionController) motionLayout.B.get(obj);
        if (motionController == null) {
            return 0;
        }
        motionController.b(fArr, i);
        return i;
    }

    public void getAnimationRectangles(Object obj, float[] fArr) {
        MotionLayout motionLayout = this.a;
        MotionScene motionScene = motionLayout.r;
        if (motionScene == null) {
            return;
        }
        int duration = motionScene.getDuration() / 16;
        MotionController motionController = (MotionController) motionLayout.B.get(obj);
        if (motionController == null) {
            return;
        }
        float f2 = 1.0f / (duration - 1);
        for (int i = 0; i < duration; i++) {
            motionController.j[0].getPos(motionController.c(i * f2, null), motionController.p);
            motionController.f.h(motionController.o, motionController.p, fArr, i * 8);
        }
    }

    public String getEndState() {
        MotionLayout motionLayout = this.a;
        int endState = motionLayout.getEndState();
        if (this.e == endState) {
            return this.c;
        }
        MotionScene motionScene = motionLayout.r;
        String strLookUpConstraintName = motionScene == null ? null : motionScene.lookUpConstraintName(endState);
        if (strLookUpConstraintName != null) {
            this.c = strLookUpConstraintName;
            this.e = endState;
        }
        return strLookUpConstraintName;
    }

    public int getKeyFrameInfo(Object obj, int i, int[] iArr) {
        MotionController motionController = (MotionController) this.a.B.get((View) obj);
        if (motionController == null) {
            return 0;
        }
        return motionController.getKeyFrameInfo(i, iArr);
    }

    public float getKeyFramePosition(Object obj, int i, float f2, float f3) {
        MotionController motionController;
        return ((obj instanceof View) && (motionController = (MotionController) this.a.B.get((View) obj)) != null) ? motionController.e(i, f2, f3) : qf.HUE_RED;
    }

    public int getKeyFramePositions(Object obj, int[] iArr, float[] fArr) {
        MotionController motionController = (MotionController) this.a.B.get((View) obj);
        if (motionController == null) {
            return 0;
        }
        return motionController.getKeyFramePositions(iArr, fArr);
    }

    public Object getKeyframe(Object obj, int i, int i2) {
        MotionLayout motionLayout = this.a;
        if (motionLayout.r == null) {
            return null;
        }
        int id = ((View) obj).getId();
        MotionScene motionScene = motionLayout.r;
        motionLayout.getContext();
        return motionScene.d(i, id, i2);
    }

    public Object getKeyframeAtLocation(Object obj, float f2, float f3) {
        MotionController motionController;
        float f4;
        float f5;
        View view = (View) obj;
        MotionLayout motionLayout = this.a;
        if (motionLayout.r == null) {
            return -1;
        }
        if (view == null || (motionController = (MotionController) motionLayout.B.get(view)) == null) {
            return null;
        }
        ViewGroup viewGroup = (ViewGroup) view.getParent();
        int width = viewGroup.getWidth();
        int height = viewGroup.getHeight();
        RectF rectF = new RectF();
        w11 w11Var = motionController.f;
        float f6 = w11Var.e;
        rectF.left = f6;
        float f7 = w11Var.f;
        rectF.top = f7;
        rectF.right = f6 + w11Var.g;
        rectF.bottom = f7 + w11Var.h;
        RectF rectF2 = new RectF();
        w11 w11Var2 = motionController.g;
        float f8 = w11Var2.e;
        rectF2.left = f8;
        float f9 = w11Var2.f;
        rectF2.top = f9;
        rectF2.right = f8 + w11Var2.g;
        rectF2.bottom = f9 + w11Var2.h;
        ArrayList arrayList = motionController.w;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            int i2 = i + 1;
            Key key = (Key) arrayList.get(i);
            if (key instanceof aq0) {
                aq0 aq0Var = (aq0) key;
                f4 = f2;
                f5 = f3;
                if (aq0Var.intersects(width, height, rectF, rectF2, f4, f5)) {
                    return aq0Var;
                }
            } else {
                f4 = f2;
                f5 = f3;
            }
            f2 = f4;
            f3 = f5;
            i = i2;
        }
        return null;
    }

    public Boolean getPositionKeyframe(Object obj, Object obj2, float f2, float f3, String[] strArr, float[] fArr) {
        if (!(obj instanceof aq0)) {
            return Boolean.FALSE;
        }
        aq0 aq0Var = (aq0) obj;
        MotionLayout motionLayout = this.a;
        View view = (View) obj2;
        MotionController motionController = (MotionController) motionLayout.B.get(view);
        motionController.getClass();
        RectF rectF = new RectF();
        w11 w11Var = motionController.f;
        float f4 = w11Var.e;
        rectF.left = f4;
        float f5 = w11Var.f;
        rectF.top = f5;
        rectF.right = f4 + w11Var.g;
        rectF.bottom = f5 + w11Var.h;
        RectF rectF2 = new RectF();
        w11 w11Var2 = motionController.g;
        float f6 = w11Var2.e;
        rectF2.left = f6;
        float f7 = w11Var2.f;
        rectF2.top = f7;
        rectF2.right = f6 + w11Var2.g;
        rectF2.bottom = f7 + w11Var2.h;
        aq0Var.positionAttributes(view, rectF, rectF2, f2, f3, strArr, fArr);
        motionLayout.rebuildScene();
        motionLayout.J = true;
        return Boolean.TRUE;
    }

    public float getProgress() {
        return this.a.getProgress();
    }

    public String getStartState() {
        MotionLayout motionLayout = this.a;
        int startState = motionLayout.getStartState();
        if (this.d == startState) {
            return this.b;
        }
        MotionScene motionScene = motionLayout.r;
        String strLookUpConstraintName = motionScene == null ? null : motionScene.lookUpConstraintName(startState);
        if (strLookUpConstraintName != null) {
            this.b = strLookUpConstraintName;
            this.d = startState;
        }
        MotionScene motionScene2 = motionLayout.r;
        if (motionScene2 == null) {
            return null;
        }
        return motionScene2.lookUpConstraintName(startState);
    }

    public String getState() {
        if (this.b != null && this.c != null) {
            float progress = getProgress();
            if (progress <= 0.01f) {
                return this.b;
            }
            if (progress >= 0.99f) {
                return this.c;
            }
        }
        return this.b;
    }

    public long getTransitionTimeMs() {
        return this.a.getTransitionTimeMs();
    }

    public boolean isInTransition() {
        return (this.b == null || this.c == null) ? false : true;
    }

    public void setAttributes(int i, String str, Object obj, Object obj2) {
        View view = (View) obj;
        HashMap map = obj2 instanceof HashMap ? (HashMap) obj2 : new HashMap();
        MotionLayout motionLayout = this.a;
        MotionScene motionScene = motionLayout.r;
        int iLookUpConstraintId = motionScene == null ? 0 : motionScene.lookUpConstraintId(str);
        ConstraintSet constraintSet = motionLayout.r.getConstraintSet(iLookUpConstraintId);
        if (constraintSet == null) {
            return;
        }
        constraintSet.clear(view.getId());
        d(i, constraintSet, view, map, 0);
        d(i, constraintSet, view, map, 1);
        a(i, constraintSet, view, map, 6, 6);
        a(i, constraintSet, view, map, 6, 7);
        a(i, constraintSet, view, map, 7, 7);
        a(i, constraintSet, view, map, 7, 6);
        a(i, constraintSet, view, map, 1, 1);
        a(i, constraintSet, view, map, 1, 2);
        a(i, constraintSet, view, map, 2, 2);
        a(i, constraintSet, view, map, 2, 1);
        a(i, constraintSet, view, map, 3, 3);
        a(i, constraintSet, view, map, 3, 4);
        a(i, constraintSet, view, map, 4, 3);
        a(i, constraintSet, view, map, 4, 4);
        a(i, constraintSet, view, map, 5, 5);
        c(constraintSet, view, map, 0);
        c(constraintSet, view, map, 1);
        String str2 = (String) map.get("layout_editor_absoluteX");
        if (str2 != null) {
            constraintSet.setEditorAbsoluteX(view.getId(), b(i, str2));
        }
        String str3 = (String) map.get("layout_editor_absoluteY");
        if (str3 != null) {
            constraintSet.setEditorAbsoluteY(view.getId(), b(i, str3));
        }
        motionLayout.updateState(iLookUpConstraintId, constraintSet);
        motionLayout.requestLayout();
    }

    public void setKeyFrame(Object obj, int i, String str, Object obj2) {
        MotionLayout motionLayout = this.a;
        MotionScene motionScene = motionLayout.r;
        if (motionScene != null) {
            motionScene.setKeyframe((View) obj, i, str, obj2);
            motionLayout.H = i / 100.0f;
            motionLayout.F = qf.HUE_RED;
            motionLayout.rebuildScene();
            motionLayout.j(true);
        }
    }

    public boolean setKeyFramePosition(Object obj, int i, int i2, float f2, float f3) {
        if (!(obj instanceof View)) {
            return false;
        }
        MotionLayout motionLayout = this.a;
        if (motionLayout.r != null) {
            MotionController motionController = (MotionController) motionLayout.B.get(obj);
            int i3 = (int) (motionLayout.E * 100.0f);
            if (motionController != null) {
                View view = (View) obj;
                MotionScene.Transition transition = motionLayout.r.c;
                if (transition != null) {
                    ArrayList arrayList = transition.k;
                    int size = arrayList.size();
                    int i4 = 0;
                    while (i4 < size) {
                        Object obj2 = arrayList.get(i4);
                        i4++;
                        ArrayList<Key> keyFramesForView = ((KeyFrames) obj2).getKeyFramesForView(view.getId());
                        int size2 = keyFramesForView.size();
                        int i5 = 0;
                        while (i5 < size2) {
                            Key key = keyFramesForView.get(i5);
                            i5++;
                            if (key.a == i3) {
                                float fE = motionController.e(2, f2, f3);
                                float fE2 = motionController.e(5, f2, f3);
                                motionLayout.r.setKeyframe(view, i3, "motion:percentX", Float.valueOf(fE));
                                motionLayout.r.setKeyframe(view, i3, "motion:percentY", Float.valueOf(fE2));
                                motionLayout.rebuildScene();
                                motionLayout.j(true);
                                motionLayout.invalidate();
                                return true;
                            }
                        }
                    }
                }
            }
        }
        return false;
    }

    public void setKeyframe(Object obj, String str, Object obj2) {
        if (obj instanceof Key) {
            ((Key) obj).setValue(str, obj2);
            MotionLayout motionLayout = this.a;
            motionLayout.rebuildScene();
            motionLayout.J = true;
        }
    }

    public void setState(String str) {
        if (str == null) {
            str = "motion_base";
        }
        if (Objects.equals(this.b, str)) {
            return;
        }
        this.b = str;
        MotionScene motionScene = null;
        this.c = null;
        MotionLayout motionLayout = this.a;
        MotionScene motionScene2 = motionLayout.r;
        if (motionScene2 == null) {
            motionLayout.r = null;
        } else {
            motionScene = motionScene2;
        }
        int iLookUpConstraintId = motionScene == null ? 0 : motionScene.lookUpConstraintId(str);
        this.d = iLookUpConstraintId;
        if (iLookUpConstraintId != 0) {
            if (iLookUpConstraintId == motionLayout.getStartState()) {
                motionLayout.setProgress(qf.HUE_RED);
            } else if (iLookUpConstraintId == motionLayout.getEndState()) {
                motionLayout.setProgress(1.0f);
            } else {
                motionLayout.transitionToState(iLookUpConstraintId);
                motionLayout.setProgress(1.0f);
            }
        }
        motionLayout.requestLayout();
    }

    public void setToolPosition(float f2) {
        MotionLayout motionLayout = this.a;
        if (motionLayout.r == null) {
            motionLayout.r = null;
        }
        motionLayout.setProgress(f2);
        motionLayout.j(true);
        motionLayout.requestLayout();
        motionLayout.invalidate();
    }

    public void setTransition(String str, String str2) {
        MotionLayout motionLayout = this.a;
        MotionScene motionScene = motionLayout.r;
        if (motionScene == null) {
            motionScene = null;
            motionLayout.r = null;
        }
        int iLookUpConstraintId = motionScene == null ? 0 : motionScene.lookUpConstraintId(str);
        MotionScene motionScene2 = motionLayout.r;
        int iLookUpConstraintId2 = motionScene2 != null ? motionScene2.lookUpConstraintId(str2) : 0;
        motionLayout.setTransition(iLookUpConstraintId, iLookUpConstraintId2);
        this.d = iLookUpConstraintId;
        this.e = iLookUpConstraintId2;
        this.b = str;
        this.c = str2;
    }

    public void setViewDebug(Object obj, int i) {
        if (obj instanceof View) {
            MotionLayout motionLayout = this.a;
            MotionController motionController = (MotionController) motionLayout.B.get(obj);
            if (motionController != null) {
                motionController.setDrawPath(i);
                motionLayout.invalidate();
            }
        }
    }

    public Object getKeyframe(int i, int i2, int i3) {
        MotionLayout motionLayout = this.a;
        MotionScene motionScene = motionLayout.r;
        if (motionScene == null) {
            return null;
        }
        motionLayout.getContext();
        return motionScene.d(i, i2, i3);
    }
}
