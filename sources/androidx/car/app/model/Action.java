package androidx.car.app.model;

import android.text.TextUtils;
import defpackage.b2;
import defpackage.jj1;
import defpackage.my1;
import defpackage.qj;
import defpackage.wj;
import defpackage.yj;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public final class Action {
    public static final int FLAG_DEFAULT = 4;
    public static final int FLAG_IS_PERSISTENT = 2;
    public static final int FLAG_PRIMARY = 1;
    public static final int TYPE_CUSTOM = 1;
    static final int TYPE_STANDARD = 65536;
    private final CarColor mBackgroundColor;
    private final int mFlags;
    private final CarIcon mIcon;
    private final boolean mIsEnabled;
    private final OnClickDelegate mOnClickDelegate;
    private final CarText mTitle;
    private final int mType;
    public static final int TYPE_APP_ICON = 65538;
    public static final Action APP_ICON = new Action(TYPE_APP_ICON);
    public static final int TYPE_COMPOSE_MESSAGE = 65541;
    public static final Action COMPOSE_MESSAGE = new Action(TYPE_COMPOSE_MESSAGE);
    public static final int TYPE_BACK = 65539;
    public static final Action BACK = new Action(TYPE_BACK);
    public static final int TYPE_PAN = 65540;
    public static final Action PAN = new Action(TYPE_PAN);

    private Action(int i) {
        if (i == 1) {
            jj1.h("Standard action constructor used with non standard type");
            throw null;
        }
        this.mTitle = null;
        this.mIcon = null;
        this.mBackgroundColor = CarColor.DEFAULT;
        this.mOnClickDelegate = null;
        this.mType = i;
        this.mFlags = 0;
        this.mIsEnabled = true;
    }

    public static boolean isStandardActionType(int i) {
        return (i & 65536) != 0;
    }

    public static String typeToString(int i) {
        if (i == 1) {
            return "CUSTOM";
        }
        switch (i) {
            case TYPE_APP_ICON /* 65538 */:
                return "APP_ICON";
            case TYPE_BACK /* 65539 */:
                return "BACK";
            case TYPE_PAN /* 65540 */:
                return "PAN";
            case TYPE_COMPOSE_MESSAGE /* 65541 */:
                return "COMPOSE_MESSAGE";
            default:
                return "<unknown>";
        }
    }

    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof Action)) {
            return false;
        }
        Action action = (Action) obj;
        if (Objects.equals(this.mTitle, action.mTitle) && this.mType == action.mType && Objects.equals(this.mIcon, action.mIcon)) {
            if (Boolean.valueOf(this.mOnClickDelegate == null).equals(Boolean.valueOf(action.mOnClickDelegate == null)) && Integer.valueOf(this.mFlags).equals(Integer.valueOf(action.mFlags)) && this.mIsEnabled == action.mIsEnabled) {
                return true;
            }
        }
        return false;
    }

    public CarColor getBackgroundColor() {
        return this.mBackgroundColor;
    }

    public int getFlags() {
        return this.mFlags;
    }

    public CarIcon getIcon() {
        return this.mIcon;
    }

    public OnClickDelegate getOnClickDelegate() {
        return this.mOnClickDelegate;
    }

    public CarText getTitle() {
        return this.mTitle;
    }

    public int getType() {
        return this.mType;
    }

    public int hashCode() {
        return Objects.hash(this.mTitle, Integer.valueOf(this.mType), Boolean.valueOf(this.mOnClickDelegate == null), Boolean.valueOf(this.mIcon == null), Boolean.valueOf(this.mIsEnabled));
    }

    public boolean isEnabled() {
        return this.mIsEnabled;
    }

    public boolean isStandard() {
        return isStandardActionType(this.mType);
    }

    public String toString() {
        return "[type: " + typeToString(this.mType) + ", icon: " + this.mIcon + ", bkg: " + this.mBackgroundColor + ", isEnabled: " + this.mIsEnabled + "]";
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public boolean a;
        public CarText b;
        public CarIcon c;
        public OnClickDelegate d;
        public CarColor e;
        public final int f;
        public int g;

        public Builder(Action action) {
            this.a = true;
            CarColor carColor = CarColor.DEFAULT;
            this.e = carColor;
            this.f = 1;
            this.g = 0;
            Objects.requireNonNull(action);
            this.f = action.getType();
            this.c = action.getIcon();
            this.b = action.getTitle();
            this.d = action.getOnClickDelegate();
            CarColor backgroundColor = action.getBackgroundColor();
            this.e = backgroundColor != null ? backgroundColor : carColor;
            this.g = action.getFlags();
            this.a = action.isEnabled();
        }

        public Action build() {
            CarText carText;
            CarText carText2;
            int i = this.f;
            if (!Action.isStandardActionType(i) && this.c == null && ((carText2 = this.b) == null || TextUtils.isEmpty(carText2.toString()))) {
                my1.k("An action must have either an icon or a title");
                return null;
            }
            if (i == 65538 || i == 65539) {
                if (this.d != null) {
                    my1.k(b2.j(i, "An on-click listener can't be set on an action of type "));
                    return null;
                }
                if (this.c != null || ((carText = this.b) != null && !TextUtils.isEmpty(carText.toString()))) {
                    my1.k("An icon or title can't be set on the standard back or app-icon action");
                    return null;
                }
            }
            if (i == 65540 && this.d != null) {
                my1.k("An on-click listener can't be set on the pan mode action");
                return null;
            }
            if (i == 65541) {
                if (this.d != null) {
                    my1.k("An on-click listener can't be set on the compose action");
                    return null;
                }
                CarText carText3 = this.b;
                if (carText3 != null && !TextUtils.isEmpty(carText3.toString())) {
                    my1.k("A title can't be set on the standard compose action");
                    return null;
                }
            }
            return new Action(this);
        }

        public Builder setBackgroundColor(CarColor carColor) {
            qj qjVar = qj.UNCONSTRAINED;
            Objects.requireNonNull(carColor);
            qjVar.a(carColor);
            this.e = carColor;
            return this;
        }

        public Builder setEnabled(boolean z) {
            this.a = z;
            return this;
        }

        public Builder setFlags(int i) {
            this.g = i | this.g;
            return this;
        }

        public Builder setIcon(CarIcon carIcon) {
            wj wjVar = wj.DEFAULT;
            Objects.requireNonNull(carIcon);
            wjVar.b(carIcon);
            this.c = carIcon;
            return this;
        }

        public Builder setOnClickListener(OnClickListener onClickListener) {
            this.d = OnClickDelegateImpl.create(onClickListener);
            return this;
        }

        public Builder setTitle(CharSequence charSequence) {
            Objects.requireNonNull(charSequence);
            this.b = CarText.create(charSequence);
            return this;
        }

        public Builder setTitle(CarText carText) {
            Objects.requireNonNull(carText);
            this.b = carText;
            return this;
        }

        public Builder() {
            this.a = true;
            this.e = CarColor.DEFAULT;
            this.f = 1;
            this.g = 0;
        }
    }

    public Action(Builder builder) {
        this.mTitle = builder.b;
        this.mIcon = builder.c;
        this.mBackgroundColor = builder.e;
        this.mOnClickDelegate = builder.d;
        this.mType = builder.f;
        this.mFlags = builder.g;
        this.mIsEnabled = builder.a;
    }

    private Action() {
        this.mTitle = null;
        this.mIcon = null;
        this.mBackgroundColor = CarColor.DEFAULT;
        this.mOnClickDelegate = null;
        this.mType = 1;
        this.mFlags = 0;
        this.mIsEnabled = true;
    }
}
