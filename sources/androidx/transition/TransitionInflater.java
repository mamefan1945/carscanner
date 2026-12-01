package androidx.transition;

import android.content.Context;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.util.AttributeSet;
import android.util.Xml;
import android.view.InflateException;
import android.view.ViewGroup;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import defpackage.b2;
import defpackage.e72;
import defpackage.ib;
import defpackage.my1;
import defpackage.oc1;
import defpackage.t31;
import defpackage.wm3;
import java.io.IOException;
import java.lang.reflect.Constructor;
import org.xmlpull.v1.XmlPullParser;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class TransitionInflater {
    public static final Class[] b = {Context.class, AttributeSet.class};
    public static final ib c = new ib(0);
    public final Context a;

    public TransitionInflater(Context context) {
        this.a = context;
    }

    public static TransitionInflater from(Context context) {
        return new TransitionInflater(context);
    }

    public final Object a(AttributeSet attributeSet, Class cls, String str) {
        Object objNewInstance;
        Class<? extends U> clsAsSubclass;
        String attributeValue = attributeSet.getAttributeValue(null, "class");
        if (attributeValue == null) {
            throw new InflateException(str.concat(" tag must have a 'class' attribute"));
        }
        try {
            ib ibVar = c;
            synchronized (ibVar) {
                try {
                    Constructor constructor = (Constructor) ibVar.get(attributeValue);
                    if (constructor == null && (clsAsSubclass = Class.forName(attributeValue, false, this.a.getClassLoader()).asSubclass(cls)) != 0) {
                        constructor = clsAsSubclass.getConstructor(b);
                        constructor.setAccessible(true);
                        ibVar.put(attributeValue, constructor);
                    }
                    objNewInstance = constructor.newInstance(this.a, attributeSet);
                } catch (Throwable th) {
                    throw th;
                }
            }
            return objNewInstance;
        } catch (Exception e) {
            throw new InflateException("Could not instantiate " + cls + " class " + attributeValue, e);
        }
    }

    /* JADX WARN: Code duplicated, block: B:112:0x01d7  */
    /* JADX WARN: Code duplicated, block: B:134:0x01d1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:135:0x01e3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:136:0x01dc A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:137:0x01e7 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:140:0x0016 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:141:0x0016 A[SYNTHETIC] */
    public final Transition b(XmlPullParser xmlPullParser, AttributeSet attributeSet, Transition transition) throws XmlPullParserException, IOException {
        Transition transition2;
        int depth = xmlPullParser.getDepth();
        TransitionSet transitionSet = transition instanceof TransitionSet ? (TransitionSet) transition : null;
        Transition transitionSet2 = null;
        while (true) {
            int next = xmlPullParser.next();
            if ((next == 3 && xmlPullParser.getDepth() <= depth) || next == 1) {
                break;
            }
            int i = 2;
            if (next == 2) {
                String name = xmlPullParser.getName();
                boolean zEquals = "fade".equals(name);
                Context context = this.a;
                if (zEquals) {
                    transitionSet2 = new Fade(context, attributeSet);
                } else if ("changeBounds".equals(name)) {
                    transitionSet2 = new ChangeBounds(context, attributeSet);
                } else if ("slide".equals(name)) {
                    transitionSet2 = new Slide(context, attributeSet);
                } else if ("explode".equals(name)) {
                    transitionSet2 = new Explode(context, attributeSet);
                } else if ("changeImageTransform".equals(name)) {
                    transitionSet2 = new ChangeImageTransform(context, attributeSet);
                } else if ("changeTransform".equals(name)) {
                    transitionSet2 = new ChangeTransform(context, attributeSet);
                } else if ("changeClipBounds".equals(name)) {
                    transitionSet2 = new ChangeClipBounds(context, attributeSet);
                } else if (TypedValues.TransitionType.S_AUTO_TRANSITION.equals(name)) {
                    transitionSet2 = new AutoTransition(context, attributeSet);
                } else if ("changeScroll".equals(name)) {
                    transitionSet2 = new ChangeScroll(context, attributeSet);
                } else if ("transitionSet".equals(name)) {
                    transitionSet2 = new TransitionSet(context, attributeSet);
                } else if ("transition".equals(name)) {
                    transitionSet2 = (Transition) a(attributeSet, Transition.class, "transition");
                } else {
                    if ("targets".equals(name)) {
                        int depth2 = xmlPullParser.getDepth();
                        while (true) {
                            int next2 = xmlPullParser.next();
                            if ((next2 == 3 && xmlPullParser.getDepth() <= depth2) || next2 == 1) {
                                break;
                            }
                            if (next2 == i) {
                                if (!xmlPullParser.getName().equals(TypedValues.AttributesType.S_TARGET)) {
                                    my1.o(xmlPullParser.getName(), "Unknown scene name: ");
                                    return null;
                                }
                                TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, wm3.a);
                                int resourceId = !e72.d(xmlPullParser, "targetId") ? 0 : typedArrayObtainStyledAttributes.getResourceId(1, 0);
                                if (resourceId != 0) {
                                    transition.addTarget(resourceId);
                                } else {
                                    int resourceId2 = !e72.d(xmlPullParser, "excludeId") ? 0 : typedArrayObtainStyledAttributes.getResourceId(i, 0);
                                    if (resourceId2 != 0) {
                                        transition.excludeTarget(resourceId2, true);
                                    } else {
                                        String strC = e72.c(typedArrayObtainStyledAttributes, xmlPullParser, "targetName", 4);
                                        if (strC != null) {
                                            transition.addTarget(strC);
                                        } else {
                                            String strC2 = e72.c(typedArrayObtainStyledAttributes, xmlPullParser, "excludeName", 5);
                                            if (strC2 != null) {
                                                transition.excludeTarget(strC2, true);
                                            } else {
                                                String strC3 = e72.c(typedArrayObtainStyledAttributes, xmlPullParser, "excludeClass", 3);
                                                if (strC3 != null) {
                                                    try {
                                                        transition.excludeTarget(Class.forName(strC3), true);
                                                    } catch (ClassNotFoundException e) {
                                                        typedArrayObtainStyledAttributes.recycle();
                                                        oc1.g(b2.p("Could not create ", strC3), e);
                                                        return null;
                                                    }
                                                } else {
                                                    String strC4 = e72.c(typedArrayObtainStyledAttributes, xmlPullParser, "targetClass", 0);
                                                    if (strC4 != null) {
                                                        transition.addTarget(Class.forName(strC4));
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                typedArrayObtainStyledAttributes.recycle();
                                i = 2;
                            }
                        }
                    } else {
                        transition2 = null;
                        if ("arcMotion".equals(name)) {
                            if (transition == null) {
                                t31.b("Invalid use of arcMotion element");
                                return null;
                            }
                            transition.setPathMotion(new ArcMotion(context, attributeSet));
                        } else if ("pathMotion".equals(name)) {
                            if (transition == null) {
                                t31.b("Invalid use of pathMotion element");
                                return null;
                            }
                            transition.setPathMotion((PathMotion) a(attributeSet, PathMotion.class, "pathMotion"));
                        } else {
                            if (!"patternPathMotion".equals(name)) {
                                my1.o(xmlPullParser.getName(), "Unknown scene name: ");
                                return null;
                            }
                            if (transition == null) {
                                t31.b("Invalid use of patternPathMotion element");
                                return null;
                            }
                            transition.setPathMotion(new PatternPathMotion(context, attributeSet));
                        }
                    }
                    if (transitionSet2 == null) {
                        continue;
                    } else {
                        if (!xmlPullParser.isEmptyElementTag()) {
                            b(xmlPullParser, attributeSet, transitionSet2);
                        }
                        if (transitionSet != null) {
                            transitionSet.addTransition(transitionSet2);
                            transitionSet2 = transition2;
                        } else if (transition == null) {
                            throw new InflateException("Could not add transition to another transition.");
                        }
                    }
                }
                transition2 = null;
                if (transitionSet2 == null) {
                    continue;
                } else {
                    if (!xmlPullParser.isEmptyElementTag()) {
                        b(xmlPullParser, attributeSet, transitionSet2);
                    }
                    if (transitionSet != null) {
                        transitionSet.addTransition(transitionSet2);
                        transitionSet2 = transition2;
                    } else if (transition == null) {
                        throw new InflateException("Could not add transition to another transition.");
                    }
                }
            }
        }
        return transitionSet2;
    }

    public final TransitionManager c(XmlResourceParser xmlResourceParser, AttributeSet attributeSet, ViewGroup viewGroup) throws XmlPullParserException, IOException {
        Transition transitionInflateTransition;
        int depth = xmlResourceParser.getDepth();
        TransitionManager transitionManager = null;
        while (true) {
            int next = xmlResourceParser.next();
            if ((next == 3 && xmlResourceParser.getDepth() <= depth) || next == 1) {
                break;
            }
            if (next == 2) {
                String name = xmlResourceParser.getName();
                if (name.equals("transitionManager")) {
                    transitionManager = new TransitionManager();
                } else {
                    if (!name.equals("transition") || transitionManager == null) {
                        my1.o(xmlResourceParser.getName(), "Unknown scene name: ");
                        return null;
                    }
                    int[] iArr = wm3.b;
                    Context context = this.a;
                    TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, iArr);
                    int resourceId = xmlResourceParser.getAttributeValue("http://schemas.android.com/apk/res/android", "transition") != null ? typedArrayObtainStyledAttributes.getResourceId(2, -1) : -1;
                    int resourceId2 = xmlResourceParser.getAttributeValue("http://schemas.android.com/apk/res/android", "fromScene") != null ? typedArrayObtainStyledAttributes.getResourceId(0, -1) : -1;
                    Scene sceneForLayout = resourceId2 < 0 ? null : Scene.getSceneForLayout(viewGroup, resourceId2, context);
                    int resourceId3 = xmlResourceParser.getAttributeValue("http://schemas.android.com/apk/res/android", "toScene") != null ? typedArrayObtainStyledAttributes.getResourceId(1, -1) : -1;
                    Scene sceneForLayout2 = resourceId3 < 0 ? null : Scene.getSceneForLayout(viewGroup, resourceId3, context);
                    if (resourceId >= 0 && (transitionInflateTransition = inflateTransition(resourceId)) != null) {
                        if (sceneForLayout2 == null) {
                            t31.b(b2.j(resourceId, "No toScene for transition ID "));
                            return null;
                        }
                        if (sceneForLayout == null) {
                            transitionManager.setTransition(sceneForLayout2, transitionInflateTransition);
                        } else {
                            transitionManager.setTransition(sceneForLayout, sceneForLayout2, transitionInflateTransition);
                        }
                    }
                    typedArrayObtainStyledAttributes.recycle();
                }
            }
        }
        return transitionManager;
    }

    public Transition inflateTransition(int i) {
        XmlResourceParser xml = this.a.getResources().getXml(i);
        try {
            try {
                Transition transitionB = b(xml, Xml.asAttributeSet(xml), null);
                xml.close();
                return transitionB;
            } catch (IOException e) {
                throw new InflateException(xml.getPositionDescription() + ": " + e.getMessage(), e);
            } catch (XmlPullParserException e2) {
                throw new InflateException(e2.getMessage(), e2);
            }
        } catch (Throwable th) {
            xml.close();
            throw th;
        }
    }

    public TransitionManager inflateTransitionManager(int i, ViewGroup viewGroup) {
        XmlResourceParser xml = this.a.getResources().getXml(i);
        try {
            try {
                TransitionManager transitionManagerC = c(xml, Xml.asAttributeSet(xml), viewGroup);
                xml.close();
                return transitionManagerC;
            } catch (IOException e) {
                InflateException inflateException = new InflateException(xml.getPositionDescription() + ": " + e.getMessage());
                inflateException.initCause(e);
                throw inflateException;
            } catch (XmlPullParserException e2) {
                InflateException inflateException2 = new InflateException(e2.getMessage());
                inflateException2.initCause(e2);
                throw inflateException2;
            }
        } catch (Throwable th) {
            xml.close();
            throw th;
        }
    }
}
