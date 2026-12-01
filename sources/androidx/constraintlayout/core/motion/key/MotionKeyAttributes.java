package androidx.constraintlayout.core.motion.key;

import androidx.constraintlayout.core.motion.CustomVariable;
import androidx.constraintlayout.core.motion.utils.SplineSet;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import defpackage.b2;
import java.io.PrintStream;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MotionKeyAttributes extends MotionKey {
    public static final int KEY_TYPE = 1;
    public int a = -1;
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
    public float m = Float.NaN;
    public float n = Float.NaN;
    public float o = Float.NaN;

    public MotionKeyAttributes() {
        this.mType = 1;
        this.mCustom = new HashMap<>();
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey
    public void addValues(HashMap<String, SplineSet> map) {
        for (String str : map.keySet()) {
            SplineSet splineSet = map.get(str);
            if (splineSet != null) {
                if (!str.startsWith("CUSTOM")) {
                    switch (str) {
                        case "rotationX":
                            if (Float.isNaN(this.e)) {
                                break;
                            } else {
                                splineSet.setPoint(this.mFramePosition, this.e);
                                break;
                            }
                            break;
                        case "rotationY":
                            if (Float.isNaN(this.f)) {
                                break;
                            } else {
                                splineSet.setPoint(this.mFramePosition, this.f);
                                break;
                            }
                            break;
                        case "rotationZ":
                            if (Float.isNaN(this.d)) {
                                break;
                            } else {
                                splineSet.setPoint(this.mFramePosition, this.d);
                                break;
                            }
                            break;
                        case "translationX":
                            if (Float.isNaN(this.l)) {
                                break;
                            } else {
                                splineSet.setPoint(this.mFramePosition, this.l);
                                break;
                            }
                            break;
                        case "translationY":
                            if (Float.isNaN(this.m)) {
                                break;
                            } else {
                                splineSet.setPoint(this.mFramePosition, this.m);
                                break;
                            }
                            break;
                        case "translationZ":
                            if (Float.isNaN(this.n)) {
                                break;
                            } else {
                                splineSet.setPoint(this.mFramePosition, this.n);
                                break;
                            }
                            break;
                        case "progress":
                            if (Float.isNaN(this.o)) {
                                break;
                            } else {
                                splineSet.setPoint(this.mFramePosition, this.o);
                                break;
                            }
                            break;
                        case "pivotX":
                            if (Float.isNaN(this.e)) {
                                break;
                            } else {
                                splineSet.setPoint(this.mFramePosition, this.g);
                                break;
                            }
                            break;
                        case "pivotY":
                            if (Float.isNaN(this.f)) {
                                break;
                            } else {
                                splineSet.setPoint(this.mFramePosition, this.h);
                                break;
                            }
                            break;
                        case "scaleX":
                            if (Float.isNaN(this.j)) {
                                break;
                            } else {
                                splineSet.setPoint(this.mFramePosition, this.j);
                                break;
                            }
                            break;
                        case "scaleY":
                            if (Float.isNaN(this.k)) {
                                break;
                            } else {
                                splineSet.setPoint(this.mFramePosition, this.k);
                                break;
                            }
                            break;
                        case "elevation":
                            if (Float.isNaN(this.c)) {
                                break;
                            } else {
                                splineSet.setPoint(this.mFramePosition, this.c);
                                break;
                            }
                            break;
                        case "alpha":
                            if (Float.isNaN(this.b)) {
                                break;
                            } else {
                                splineSet.setPoint(this.mFramePosition, this.b);
                                break;
                            }
                            break;
                        case "pathRotate":
                            if (Float.isNaN(this.i)) {
                                break;
                            } else {
                                splineSet.setPoint(this.mFramePosition, this.i);
                                break;
                            }
                            break;
                        default:
                            System.err.println("not supported by KeyAttributes ".concat(str));
                            break;
                    }
                } else {
                    CustomVariable customVariable = this.mCustom.get(str.substring(7));
                    if (customVariable != null) {
                        ((SplineSet.CustomSpline) splineSet).setPoint(this.mFramePosition, customVariable);
                    }
                }
            }
        }
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey
    public void getAttributeNames(HashSet<String> hashSet) {
        if (!Float.isNaN(this.b)) {
            hashSet.add("alpha");
        }
        if (!Float.isNaN(this.c)) {
            hashSet.add("elevation");
        }
        if (!Float.isNaN(this.d)) {
            hashSet.add("rotationZ");
        }
        if (!Float.isNaN(this.e)) {
            hashSet.add("rotationX");
        }
        if (!Float.isNaN(this.f)) {
            hashSet.add("rotationY");
        }
        if (!Float.isNaN(this.g)) {
            hashSet.add("pivotX");
        }
        if (!Float.isNaN(this.h)) {
            hashSet.add("pivotY");
        }
        if (!Float.isNaN(this.l)) {
            hashSet.add("translationX");
        }
        if (!Float.isNaN(this.m)) {
            hashSet.add("translationY");
        }
        if (!Float.isNaN(this.n)) {
            hashSet.add("translationZ");
        }
        if (!Float.isNaN(this.i)) {
            hashSet.add("pathRotate");
        }
        if (!Float.isNaN(this.j)) {
            hashSet.add("scaleX");
        }
        if (!Float.isNaN(this.k)) {
            hashSet.add("scaleY");
        }
        if (!Float.isNaN(this.o)) {
            hashSet.add("progress");
        }
        if (this.mCustom.size() > 0) {
            Iterator<String> it = this.mCustom.keySet().iterator();
            while (it.hasNext()) {
                hashSet.add("CUSTOM," + it.next());
            }
        }
    }

    public int getCurveFit() {
        return this.a;
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey, androidx.constraintlayout.core.motion.utils.TypedValues
    public int getId(String str) {
        return b2.e(str);
    }

    public void printAttributes() {
        float f;
        HashSet<String> hashSet = new HashSet<>();
        getAttributeNames(hashSet);
        System.out.println(" ------------- " + this.mFramePosition + " -------------");
        String[] strArr = (String[]) hashSet.toArray(new String[0]);
        for (int i = 0; i < strArr.length; i++) {
            int iE = b2.e(strArr[i]);
            PrintStream printStream = System.out;
            StringBuilder sb = new StringBuilder();
            sb.append(strArr[i]);
            sb.append(":");
            if (iE != 100) {
                switch (iE) {
                    case 303:
                        f = this.b;
                        break;
                    case 304:
                        f = this.l;
                        break;
                    case 305:
                        f = this.m;
                        break;
                    case 306:
                        f = this.n;
                        break;
                    case 307:
                        f = this.c;
                        break;
                    case 308:
                        f = this.e;
                        break;
                    case 309:
                        f = this.f;
                        break;
                    case 310:
                        f = this.d;
                        break;
                    case 311:
                        f = this.j;
                        break;
                    case 312:
                        f = this.k;
                        break;
                    case 313:
                        f = this.g;
                        break;
                    case 314:
                        f = this.h;
                        break;
                    case 315:
                        f = this.o;
                        break;
                    case TypedValues.AttributesType.TYPE_PATH_ROTATE /* 316 */:
                        f = this.i;
                        break;
                    default:
                        f = Float.NaN;
                        break;
                }
            } else {
                f = this.mFramePosition;
            }
            sb.append(f);
            printStream.println(sb.toString());
        }
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey
    public final void setInterpolation(HashMap map) {
        if (!Float.isNaN(this.b)) {
            map.put("alpha", Integer.valueOf(this.a));
        }
        if (!Float.isNaN(this.c)) {
            map.put("elevation", Integer.valueOf(this.a));
        }
        if (!Float.isNaN(this.d)) {
            map.put("rotationZ", Integer.valueOf(this.a));
        }
        if (!Float.isNaN(this.e)) {
            map.put("rotationX", Integer.valueOf(this.a));
        }
        if (!Float.isNaN(this.f)) {
            map.put("rotationY", Integer.valueOf(this.a));
        }
        if (!Float.isNaN(this.g)) {
            map.put("pivotX", Integer.valueOf(this.a));
        }
        if (!Float.isNaN(this.h)) {
            map.put("pivotY", Integer.valueOf(this.a));
        }
        if (!Float.isNaN(this.l)) {
            map.put("translationX", Integer.valueOf(this.a));
        }
        if (!Float.isNaN(this.m)) {
            map.put("translationY", Integer.valueOf(this.a));
        }
        if (!Float.isNaN(this.n)) {
            map.put("translationZ", Integer.valueOf(this.a));
        }
        if (!Float.isNaN(this.i)) {
            map.put("pathRotate", Integer.valueOf(this.a));
        }
        if (!Float.isNaN(this.j)) {
            map.put("scaleX", Integer.valueOf(this.a));
        }
        if (!Float.isNaN(this.k)) {
            map.put("scaleY", Integer.valueOf(this.a));
        }
        if (!Float.isNaN(this.o)) {
            map.put("progress", Integer.valueOf(this.a));
        }
        if (this.mCustom.size() > 0) {
            Iterator<String> it = this.mCustom.keySet().iterator();
            while (it.hasNext()) {
                map.put(b2.p("CUSTOM,", it.next()), Integer.valueOf(this.a));
            }
        }
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey, androidx.constraintlayout.core.motion.utils.TypedValues
    public final boolean setValue(int i, float f) {
        if (i == 100) {
            this.i = f;
            return true;
        }
        switch (i) {
            case 303:
                this.b = f;
                return true;
            case 304:
                this.l = f;
                return true;
            case 305:
                this.m = f;
                return true;
            case 306:
                this.n = f;
                return true;
            case 307:
                this.c = f;
                return true;
            case 308:
                this.e = f;
                return true;
            case 309:
                this.f = f;
                return true;
            case 310:
                this.d = f;
                return true;
            case 311:
                this.j = f;
                return true;
            case 312:
                this.k = f;
                return true;
            case 313:
                this.g = f;
                return true;
            case 314:
                this.h = f;
                return true;
            case 315:
                this.o = f;
                return true;
            case TypedValues.AttributesType.TYPE_PATH_ROTATE /* 316 */:
                this.i = f;
                return true;
            default:
                return super.setValue(i, f);
        }
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey
    /* JADX INFO: renamed from: clone */
    public MotionKey mo1clone() {
        return null;
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey, androidx.constraintlayout.core.motion.utils.TypedValues
    public final boolean setValue(int i, int i2) {
        if (i == 100) {
            this.mFramePosition = i2;
            return true;
        }
        if (i != 301) {
            if (i == 302 || setValue(i, i2)) {
                return true;
            }
            return super.setValue(i, i2);
        }
        this.a = i2;
        return true;
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey, androidx.constraintlayout.core.motion.utils.TypedValues
    public final boolean setValue(int i, String str) {
        if (i == 101 || i == 317) {
            return true;
        }
        return super.setValue(i, str);
    }
}
