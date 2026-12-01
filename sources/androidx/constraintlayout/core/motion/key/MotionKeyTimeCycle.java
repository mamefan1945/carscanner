package androidx.constraintlayout.core.motion.key;

import androidx.constraintlayout.core.motion.CustomVariable;
import androidx.constraintlayout.core.motion.utils.SplineSet;
import androidx.constraintlayout.core.motion.utils.TimeCycleSplineSet;
import androidx.constraintlayout.core.motion.utils.Utils;
import defpackage.b2;
import defpackage.qf;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MotionKeyTimeCycle extends MotionKey {
    public static final int KEY_TYPE = 3;
    public float a = Float.NaN;
    public float b = Float.NaN;
    public float c = Float.NaN;
    public float d = Float.NaN;
    public float e = Float.NaN;
    public float f = Float.NaN;
    public float g = Float.NaN;
    public float h = Float.NaN;
    public float i = Float.NaN;
    public float j = Float.NaN;
    public float k = Float.NaN;
    public float l = Float.NaN;
    public int m = 0;
    public float n = Float.NaN;
    public float o = qf.HUE_RED;

    public MotionKeyTimeCycle() {
        this.mType = 3;
        this.mCustom = new HashMap<>();
    }

    public final void a(MotionKey motionKey) {
        super.copy(motionKey);
        MotionKeyTimeCycle motionKeyTimeCycle = (MotionKeyTimeCycle) motionKey;
        motionKeyTimeCycle.getClass();
        this.m = motionKeyTimeCycle.m;
        this.n = motionKeyTimeCycle.n;
        this.o = motionKeyTimeCycle.o;
        this.l = motionKeyTimeCycle.l;
        this.a = motionKeyTimeCycle.a;
        this.b = motionKeyTimeCycle.b;
        this.c = motionKeyTimeCycle.c;
        this.f = motionKeyTimeCycle.f;
        this.d = motionKeyTimeCycle.d;
        this.e = motionKeyTimeCycle.e;
        this.g = motionKeyTimeCycle.g;
        this.h = motionKeyTimeCycle.h;
        this.i = motionKeyTimeCycle.i;
        this.j = motionKeyTimeCycle.j;
        this.k = motionKeyTimeCycle.k;
    }

    public void addTimeValues(HashMap<String, TimeCycleSplineSet> map) {
        for (String str : map.keySet()) {
            TimeCycleSplineSet timeCycleSplineSet = map.get(str);
            if (timeCycleSplineSet != null) {
                if (!str.startsWith("CUSTOM")) {
                    switch (str) {
                        case "rotationX":
                            if (Float.isNaN(this.d)) {
                                break;
                            } else {
                                timeCycleSplineSet.setPoint(this.mFramePosition, this.d, this.n, this.m, this.o);
                                break;
                            }
                            break;
                        case "rotationY":
                            if (Float.isNaN(this.e)) {
                                break;
                            } else {
                                timeCycleSplineSet.setPoint(this.mFramePosition, this.e, this.n, this.m, this.o);
                                break;
                            }
                            break;
                        case "rotationZ":
                            if (Float.isNaN(this.c)) {
                                break;
                            } else {
                                timeCycleSplineSet.setPoint(this.mFramePosition, this.c, this.n, this.m, this.o);
                                break;
                            }
                            break;
                        case "translationX":
                            if (Float.isNaN(this.i)) {
                                break;
                            } else {
                                timeCycleSplineSet.setPoint(this.mFramePosition, this.i, this.n, this.m, this.o);
                                break;
                            }
                            break;
                        case "translationY":
                            if (Float.isNaN(this.j)) {
                                break;
                            } else {
                                timeCycleSplineSet.setPoint(this.mFramePosition, this.j, this.n, this.m, this.o);
                                break;
                            }
                            break;
                        case "translationZ":
                            if (Float.isNaN(this.k)) {
                                break;
                            } else {
                                timeCycleSplineSet.setPoint(this.mFramePosition, this.k, this.n, this.m, this.o);
                                break;
                            }
                            break;
                        case "progress":
                            if (Float.isNaN(this.l)) {
                                break;
                            } else {
                                timeCycleSplineSet.setPoint(this.mFramePosition, this.l, this.n, this.m, this.o);
                                break;
                            }
                            break;
                        case "scaleX":
                            if (Float.isNaN(this.g)) {
                                break;
                            } else {
                                timeCycleSplineSet.setPoint(this.mFramePosition, this.g, this.n, this.m, this.o);
                                break;
                            }
                            break;
                        case "scaleY":
                            if (Float.isNaN(this.h)) {
                                break;
                            } else {
                                timeCycleSplineSet.setPoint(this.mFramePosition, this.h, this.n, this.m, this.o);
                                break;
                            }
                            break;
                        case "elevation":
                            if (Float.isNaN(this.k)) {
                                break;
                            } else {
                                timeCycleSplineSet.setPoint(this.mFramePosition, this.k, this.n, this.m, this.o);
                                break;
                            }
                            break;
                        case "alpha":
                            if (Float.isNaN(this.a)) {
                                break;
                            } else {
                                timeCycleSplineSet.setPoint(this.mFramePosition, this.a, this.n, this.m, this.o);
                                break;
                            }
                            break;
                        case "pathRotate":
                            if (Float.isNaN(this.f)) {
                                break;
                            } else {
                                timeCycleSplineSet.setPoint(this.mFramePosition, this.f, this.n, this.m, this.o);
                                break;
                            }
                            break;
                        default:
                            Utils.loge("KeyTimeCycles", "UNKNOWN addValues \"" + str + "\"");
                            break;
                    }
                } else {
                    CustomVariable customVariable = this.mCustom.get(str.substring(7));
                    if (customVariable != null) {
                        ((TimeCycleSplineSet.CustomVarSet) timeCycleSplineSet).setPoint(this.mFramePosition, customVariable, this.n, this.m, this.o);
                    }
                }
            }
        }
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey
    /* JADX INFO: renamed from: clone */
    public MotionKey mo1clone() {
        MotionKeyTimeCycle motionKeyTimeCycle = new MotionKeyTimeCycle();
        motionKeyTimeCycle.a(this);
        return motionKeyTimeCycle;
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey
    public final /* bridge */ /* synthetic */ MotionKey copy(MotionKey motionKey) {
        a(motionKey);
        return this;
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey
    public void getAttributeNames(HashSet<String> hashSet) {
        if (!Float.isNaN(this.a)) {
            hashSet.add("alpha");
        }
        if (!Float.isNaN(this.b)) {
            hashSet.add("elevation");
        }
        if (!Float.isNaN(this.c)) {
            hashSet.add("rotationZ");
        }
        if (!Float.isNaN(this.d)) {
            hashSet.add("rotationX");
        }
        if (!Float.isNaN(this.e)) {
            hashSet.add("rotationY");
        }
        if (!Float.isNaN(this.g)) {
            hashSet.add("scaleX");
        }
        if (!Float.isNaN(this.h)) {
            hashSet.add("scaleY");
        }
        if (!Float.isNaN(this.f)) {
            hashSet.add("pathRotate");
        }
        if (!Float.isNaN(this.i)) {
            hashSet.add("translationX");
        }
        if (!Float.isNaN(this.j)) {
            hashSet.add("translationY");
        }
        if (!Float.isNaN(this.k)) {
            hashSet.add("translationZ");
        }
        if (this.mCustom.size() > 0) {
            Iterator<String> it = this.mCustom.keySet().iterator();
            while (it.hasNext()) {
                hashSet.add("CUSTOM," + it.next());
            }
        }
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey, androidx.constraintlayout.core.motion.utils.TypedValues
    public int getId(String str) {
        return b2.f(str);
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey, androidx.constraintlayout.core.motion.utils.TypedValues
    public final boolean setValue(int i, float f) {
        if (i == 315) {
            this.l = Float.valueOf(f).floatValue();
            return true;
        }
        if (i == 401) {
            Integer.parseInt(Float.valueOf(f).toString());
            return true;
        }
        if (i == 403) {
            this.a = f;
            return true;
        }
        if (i == 416) {
            this.f = Float.valueOf(f).floatValue();
            return true;
        }
        if (i == 423) {
            this.n = Float.valueOf(f).floatValue();
            return true;
        }
        if (i == 424) {
            this.o = Float.valueOf(f).floatValue();
            return true;
        }
        switch (i) {
            case 304:
                this.i = Float.valueOf(f).floatValue();
                return true;
            case 305:
                this.j = Float.valueOf(f).floatValue();
                return true;
            case 306:
                this.k = Float.valueOf(f).floatValue();
                return true;
            case 307:
                this.b = Float.valueOf(f).floatValue();
                return true;
            case 308:
                this.d = Float.valueOf(f).floatValue();
                return true;
            case 309:
                this.e = Float.valueOf(f).floatValue();
                return true;
            case 310:
                this.c = Float.valueOf(f).floatValue();
                return true;
            case 311:
                this.g = Float.valueOf(f).floatValue();
                return true;
            case 312:
                this.h = Float.valueOf(f).floatValue();
                return true;
            default:
                return super.setValue(i, f);
        }
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey
    public void addValues(HashMap<String, SplineSet> map) {
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey, androidx.constraintlayout.core.motion.utils.TypedValues
    public final boolean setValue(int i, int i2) {
        if (i == 100) {
            this.mFramePosition = i2;
            return true;
        }
        if (i != 421) {
            return super.setValue(i, i2);
        }
        this.m = i2;
        return true;
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey, androidx.constraintlayout.core.motion.utils.TypedValues
    public final boolean setValue(int i, String str) {
        if (i == 420) {
            return true;
        }
        if (i != 421) {
            return super.setValue(i, str);
        }
        this.m = 7;
        return true;
    }
}
