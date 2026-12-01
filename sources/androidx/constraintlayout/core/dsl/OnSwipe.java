package androidx.constraintlayout.core.dsl;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class OnSwipe {
    public static final int FLAG_DISABLE_POST_SCROLL = 1;
    public static final int FLAG_DISABLE_SCROLL = 2;
    public Drag a;
    public Side b;
    public String c;
    public String d;
    public TouchUp e;
    public String f;
    public float g;
    public float h;
    public float i;
    public float j;
    public float k;
    public float l;
    public float m;
    public float n;
    public Boundary o;
    public Mode p;

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Boundary {
        public static final Boundary BOUNCE_BOTH;
        public static final Boundary BOUNCE_END;
        public static final Boundary BOUNCE_START;
        public static final Boundary OVERSHOOT;
        public static final /* synthetic */ Boundary[] a;

        static {
            Boundary boundary = new Boundary("OVERSHOOT", 0);
            OVERSHOOT = boundary;
            Boundary boundary2 = new Boundary("BOUNCE_START", 1);
            BOUNCE_START = boundary2;
            Boundary boundary3 = new Boundary("BOUNCE_END", 2);
            BOUNCE_END = boundary3;
            Boundary boundary4 = new Boundary("BOUNCE_BOTH", 3);
            BOUNCE_BOTH = boundary4;
            a = new Boundary[]{boundary, boundary2, boundary3, boundary4};
        }

        public static Boundary valueOf(String str) {
            return (Boundary) Enum.valueOf(Boundary.class, str);
        }

        public static Boundary[] values() {
            return (Boundary[]) a.clone();
        }
    }

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Drag {
        public static final Drag ANTICLOCKWISE;
        public static final Drag CLOCKWISE;
        public static final Drag DOWN;
        public static final Drag END;
        public static final Drag LEFT;
        public static final Drag RIGHT;
        public static final Drag START;
        public static final Drag UP;
        public static final /* synthetic */ Drag[] a;

        static {
            Drag drag = new Drag("UP", 0);
            UP = drag;
            Drag drag2 = new Drag("DOWN", 1);
            DOWN = drag2;
            Drag drag3 = new Drag("LEFT", 2);
            LEFT = drag3;
            Drag drag4 = new Drag("RIGHT", 3);
            RIGHT = drag4;
            Drag drag5 = new Drag("START", 4);
            START = drag5;
            Drag drag6 = new Drag("END", 5);
            END = drag6;
            Drag drag7 = new Drag("CLOCKWISE", 6);
            CLOCKWISE = drag7;
            Drag drag8 = new Drag("ANTICLOCKWISE", 7);
            ANTICLOCKWISE = drag8;
            a = new Drag[]{drag, drag2, drag3, drag4, drag5, drag6, drag7, drag8};
        }

        public static Drag valueOf(String str) {
            return (Drag) Enum.valueOf(Drag.class, str);
        }

        public static Drag[] values() {
            return (Drag[]) a.clone();
        }
    }

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Mode {
        public static final Mode SPRING;
        public static final Mode VELOCITY;
        public static final /* synthetic */ Mode[] a;

        static {
            Mode mode = new Mode("VELOCITY", 0);
            VELOCITY = mode;
            Mode mode2 = new Mode("SPRING", 1);
            SPRING = mode2;
            a = new Mode[]{mode, mode2};
        }

        public static Mode valueOf(String str) {
            return (Mode) Enum.valueOf(Mode.class, str);
        }

        public static Mode[] values() {
            return (Mode[]) a.clone();
        }
    }

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Side {
        public static final Side BOTTOM;
        public static final Side END;
        public static final Side LEFT;
        public static final Side MIDDLE;
        public static final Side RIGHT;
        public static final Side START;
        public static final Side TOP;
        public static final /* synthetic */ Side[] a;

        static {
            Side side = new Side("TOP", 0);
            TOP = side;
            Side side2 = new Side("LEFT", 1);
            LEFT = side2;
            Side side3 = new Side("RIGHT", 2);
            RIGHT = side3;
            Side side4 = new Side("BOTTOM", 3);
            BOTTOM = side4;
            Side side5 = new Side("MIDDLE", 4);
            MIDDLE = side5;
            Side side6 = new Side("START", 5);
            START = side6;
            Side side7 = new Side("END", 6);
            END = side7;
            a = new Side[]{side, side2, side3, side4, side5, side6, side7};
        }

        public static Side valueOf(String str) {
            return (Side) Enum.valueOf(Side.class, str);
        }

        public static Side[] values() {
            return (Side[]) a.clone();
        }
    }

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class TouchUp {
        public static final TouchUp AUTOCOMPLETE;
        public static final TouchUp DECELERATE;
        public static final TouchUp DECELERATE_COMPLETE;
        public static final TouchUp NEVER_COMPLETE_END;
        public static final TouchUp NEVER_COMPLETE_START;
        public static final TouchUp STOP;
        public static final TouchUp TO_END;
        public static final TouchUp TO_START;
        public static final /* synthetic */ TouchUp[] a;

        static {
            TouchUp touchUp = new TouchUp("AUTOCOMPLETE", 0);
            AUTOCOMPLETE = touchUp;
            TouchUp touchUp2 = new TouchUp("TO_START", 1);
            TO_START = touchUp2;
            TouchUp touchUp3 = new TouchUp("NEVER_COMPLETE_END", 2);
            NEVER_COMPLETE_END = touchUp3;
            TouchUp touchUp4 = new TouchUp("TO_END", 3);
            TO_END = touchUp4;
            TouchUp touchUp5 = new TouchUp("STOP", 4);
            STOP = touchUp5;
            TouchUp touchUp6 = new TouchUp("DECELERATE", 5);
            DECELERATE = touchUp6;
            TouchUp touchUp7 = new TouchUp("DECELERATE_COMPLETE", 6);
            DECELERATE_COMPLETE = touchUp7;
            TouchUp touchUp8 = new TouchUp("NEVER_COMPLETE_START", 7);
            NEVER_COMPLETE_START = touchUp8;
            a = new TouchUp[]{touchUp, touchUp2, touchUp3, touchUp4, touchUp5, touchUp6, touchUp7, touchUp8};
        }

        public static TouchUp valueOf(String str) {
            return (TouchUp) Enum.valueOf(TouchUp.class, str);
        }

        public static TouchUp[] values() {
            return (TouchUp[]) a.clone();
        }
    }

    public OnSwipe() {
        this.a = null;
        this.b = null;
        this.c = null;
        this.d = null;
        this.e = null;
        this.f = null;
        this.g = Float.NaN;
        this.h = Float.NaN;
        this.i = Float.NaN;
        this.j = Float.NaN;
        this.k = Float.NaN;
        this.l = Float.NaN;
        this.m = Float.NaN;
        this.n = Float.NaN;
        this.o = null;
        this.p = null;
    }

    public Mode getAutoCompleteMode() {
        return this.p;
    }

    public Drag getDragDirection() {
        return this.a;
    }

    public float getDragScale() {
        return this.i;
    }

    public float getDragThreshold() {
        return this.j;
    }

    public String getLimitBoundsTo() {
        return this.d;
    }

    public float getMaxAcceleration() {
        return this.h;
    }

    public float getMaxVelocity() {
        return this.g;
    }

    public TouchUp getOnTouchUp() {
        return this.e;
    }

    public String getRotationCenterId() {
        return this.f;
    }

    public Boundary getSpringBoundary() {
        return this.o;
    }

    public float getSpringDamping() {
        return this.k;
    }

    public float getSpringMass() {
        return this.l;
    }

    public float getSpringStiffness() {
        return this.m;
    }

    public float getSpringStopThreshold() {
        return this.n;
    }

    public String getTouchAnchorId() {
        return this.c;
    }

    public Side getTouchAnchorSide() {
        return this.b;
    }

    public void setAutoCompleteMode(Mode mode) {
        this.p = mode;
    }

    public OnSwipe setDragDirection(Drag drag) {
        this.a = drag;
        return this;
    }

    public OnSwipe setDragScale(int i) {
        this.i = i;
        return this;
    }

    public OnSwipe setDragThreshold(int i) {
        this.j = i;
        return this;
    }

    public OnSwipe setLimitBoundsTo(String str) {
        this.d = str;
        return this;
    }

    public OnSwipe setMaxAcceleration(int i) {
        this.h = i;
        return this;
    }

    public OnSwipe setMaxVelocity(int i) {
        this.g = i;
        return this;
    }

    public OnSwipe setOnTouchUp(TouchUp touchUp) {
        this.e = touchUp;
        return this;
    }

    public OnSwipe setRotateCenter(String str) {
        this.f = str;
        return this;
    }

    public OnSwipe setSpringBoundary(Boundary boundary) {
        this.o = boundary;
        return this;
    }

    public OnSwipe setSpringDamping(float f) {
        this.k = f;
        return this;
    }

    public OnSwipe setSpringMass(float f) {
        this.l = f;
        return this;
    }

    public OnSwipe setSpringStiffness(float f) {
        this.m = f;
        return this;
    }

    public OnSwipe setSpringStopThreshold(float f) {
        this.n = f;
        return this;
    }

    public OnSwipe setTouchAnchorId(String str) {
        this.c = str;
        return this;
    }

    public OnSwipe setTouchAnchorSide(Side side) {
        this.b = side;
        return this;
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("OnSwipe:{\n");
        if (this.c != null) {
            sb.append("anchor:'");
            sb.append(this.c);
            sb.append("',\n");
        }
        if (this.a != null) {
            sb.append("direction:'");
            sb.append(this.a.toString().toLowerCase());
            sb.append("',\n");
        }
        if (this.b != null) {
            sb.append("side:'");
            sb.append(this.b.toString().toLowerCase());
            sb.append("',\n");
        }
        if (!Float.isNaN(this.i)) {
            sb.append("scale:'");
            sb.append(this.i);
            sb.append("',\n");
        }
        if (!Float.isNaN(this.j)) {
            sb.append("threshold:'");
            sb.append(this.j);
            sb.append("',\n");
        }
        if (!Float.isNaN(this.g)) {
            sb.append("maxVelocity:'");
            sb.append(this.g);
            sb.append("',\n");
        }
        if (!Float.isNaN(this.h)) {
            sb.append("maxAccel:'");
            sb.append(this.h);
            sb.append("',\n");
        }
        if (this.d != null) {
            sb.append("limitBounds:'");
            sb.append(this.d);
            sb.append("',\n");
        }
        if (this.p != null) {
            sb.append("mode:'");
            sb.append(this.p.toString().toLowerCase());
            sb.append("',\n");
        }
        if (this.e != null) {
            sb.append("touchUp:'");
            sb.append(this.e.toString().toLowerCase());
            sb.append("',\n");
        }
        if (!Float.isNaN(this.l)) {
            sb.append("springMass:'");
            sb.append(this.l);
            sb.append("',\n");
        }
        if (!Float.isNaN(this.m)) {
            sb.append("springStiffness:'");
            sb.append(this.m);
            sb.append("',\n");
        }
        if (!Float.isNaN(this.k)) {
            sb.append("springDamping:'");
            sb.append(this.k);
            sb.append("',\n");
        }
        if (!Float.isNaN(this.n)) {
            sb.append("stopThreshold:'");
            sb.append(this.n);
            sb.append("',\n");
        }
        if (this.o != null) {
            sb.append("springBoundary:'");
            sb.append(this.o);
            sb.append("',\n");
        }
        if (this.f != null) {
            sb.append("around:'");
            sb.append(this.f);
            sb.append("',\n");
        }
        sb.append("},\n");
        return sb.toString();
    }

    public OnSwipe(String str, Side side, Drag drag) {
        this.d = null;
        this.e = null;
        this.f = null;
        this.g = Float.NaN;
        this.h = Float.NaN;
        this.i = Float.NaN;
        this.j = Float.NaN;
        this.k = Float.NaN;
        this.l = Float.NaN;
        this.m = Float.NaN;
        this.n = Float.NaN;
        this.o = null;
        this.p = null;
        this.c = str;
        this.b = side;
        this.a = drag;
    }
}
