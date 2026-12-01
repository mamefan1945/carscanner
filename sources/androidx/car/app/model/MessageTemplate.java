package androidx.car.app.model;

import android.util.Log;
import defpackage.a2;
import defpackage.d2;
import defpackage.my1;
import defpackage.to;
import defpackage.wj;
import defpackage.yj;
import defpackage.zj;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Iterator;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public final class MessageTemplate implements Template {
    private final List<Action> mActionList;

    @Deprecated
    private final ActionStrip mActionStrip;
    private final CarText mDebugMessage;
    private final Header mHeader;

    @Deprecated
    private final Action mHeaderAction;
    private final CarIcon mIcon;
    private final boolean mIsLoading;
    private final CarText mMessage;

    @Deprecated
    private final CarText mTitle;

    public MessageTemplate(Builder builder) {
        this.mIsLoading = builder.a;
        this.mTitle = builder.b;
        this.mMessage = builder.c;
        this.mDebugMessage = builder.d;
        this.mIcon = builder.e;
        this.mHeaderAction = builder.f;
        this.mActionStrip = builder.g;
        this.mActionList = to.a(builder.h);
        this.mHeader = builder.k;
    }

    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof MessageTemplate)) {
            return false;
        }
        MessageTemplate messageTemplate = (MessageTemplate) obj;
        return this.mIsLoading == messageTemplate.mIsLoading && Objects.equals(this.mTitle, messageTemplate.mTitle) && Objects.equals(this.mMessage, messageTemplate.mMessage) && Objects.equals(this.mDebugMessage, messageTemplate.mDebugMessage) && Objects.equals(this.mHeaderAction, messageTemplate.mHeaderAction) && Objects.equals(this.mActionList, messageTemplate.mActionList) && Objects.equals(this.mIcon, messageTemplate.mIcon) && Objects.equals(this.mActionStrip, messageTemplate.mActionStrip) && Objects.equals(this.mHeader, messageTemplate.mHeader);
    }

    @Deprecated
    public ActionStrip getActionStrip() {
        return this.mActionStrip;
    }

    public List<Action> getActions() {
        List<Action> list = this.mActionList;
        return list != null ? list : Collections.EMPTY_LIST;
    }

    public CarText getDebugMessage() {
        return this.mDebugMessage;
    }

    public Header getHeader() {
        Header header = this.mHeader;
        if (header != null) {
            return header;
        }
        if (this.mTitle == null && this.mHeaderAction == null && this.mActionStrip == null) {
            return null;
        }
        Header.Builder builder = new Header.Builder();
        CarText carText = this.mTitle;
        if (carText != null) {
            builder.setTitle(carText);
        }
        Action action = this.mHeaderAction;
        if (action != null) {
            builder.setStartHeaderAction(action);
        }
        ActionStrip actionStrip = this.mActionStrip;
        if (actionStrip != null) {
            Iterator<Action> it = actionStrip.getActions().iterator();
            while (it.hasNext()) {
                builder.addEndHeaderAction(it.next());
            }
        }
        return builder.build();
    }

    @Deprecated
    public Action getHeaderAction() {
        return this.mHeaderAction;
    }

    public CarIcon getIcon() {
        return this.mIcon;
    }

    public CarText getMessage() {
        CarText carText = this.mMessage;
        Objects.requireNonNull(carText);
        return carText;
    }

    @Deprecated
    public CarText getTitle() {
        return this.mTitle;
    }

    public int hashCode() {
        return Objects.hash(Boolean.valueOf(this.mIsLoading), this.mTitle, this.mMessage, this.mDebugMessage, this.mHeaderAction, this.mActionList, this.mIcon, this.mActionStrip, this.mHeader);
    }

    public boolean isLoading() {
        return this.mIsLoading;
    }

    public String toString() {
        return "MessageTemplate";
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public boolean a;
        public CarText b;
        public final CarText c;
        public CarText d;
        public CarIcon e;
        public Action f;
        public ActionStrip g;
        public final ArrayList h = new ArrayList();
        public Throwable i;
        public String j;
        public Header k;

        public Builder(CharSequence charSequence) {
            Objects.requireNonNull(charSequence);
            this.c = CarText.create(charSequence);
        }

        public Builder addAction(Action action) {
            Objects.requireNonNull(action);
            ArrayList arrayList = this.h;
            arrayList.add(action);
            d2.ACTIONS_CONSTRAINTS_BODY_WITH_PRIMARY_ACTION.a(arrayList);
            return this;
        }

        public MessageTemplate build() {
            if (this.a && this.e != null) {
                my1.k("Template in a loading state can not have an icon");
                return null;
            }
            if (this.c.isEmpty()) {
                my1.k("Message cannot be empty");
                return null;
            }
            String strConcat = this.j;
            if (strConcat == null) {
                strConcat = "";
            }
            if (!strConcat.isEmpty() && this.i != null) {
                strConcat = strConcat.concat("\n");
            }
            String str = strConcat + Log.getStackTraceString(this.i);
            if (!str.isEmpty()) {
                this.d = CarText.create(str);
            }
            return new MessageTemplate(this);
        }

        @Deprecated
        public Builder setActionStrip(ActionStrip actionStrip) {
            d2 d2Var = d2.ACTIONS_CONSTRAINTS_SIMPLE;
            Objects.requireNonNull(actionStrip);
            d2Var.a(actionStrip.getActions());
            this.g = actionStrip;
            return this;
        }

        public Builder setDebugMessage(Throwable th) {
            Objects.requireNonNull(th);
            this.i = th;
            return this;
        }

        public Builder setHeader(Header header) {
            if (header.getStartHeaderAction() != null) {
                this.f = header.getStartHeaderAction();
            }
            if (header.getTitle() != null) {
                this.b = header.getTitle();
            }
            if (!header.getEndHeaderActions().isEmpty()) {
                a2 a2Var = new a2();
                Iterator<Action> it = header.getEndHeaderActions().iterator();
                while (it.hasNext()) {
                    a2Var.a(it.next());
                }
                this.g = a2Var.b();
            }
            this.k = header;
            return this;
        }

        @Deprecated
        public Builder setHeaderAction(Action action) {
            d2 d2Var = d2.ACTIONS_CONSTRAINTS_HEADER;
            Objects.requireNonNull(action);
            d2Var.a(Collections.singletonList(action));
            this.f = action;
            return this;
        }

        public Builder setIcon(CarIcon carIcon) {
            wj wjVar = wj.DEFAULT;
            Objects.requireNonNull(carIcon);
            wjVar.b(carIcon);
            this.e = carIcon;
            return this;
        }

        public Builder setLoading(boolean z) {
            this.a = z;
            return this;
        }

        @Deprecated
        public Builder setTitle(CharSequence charSequence) {
            Objects.requireNonNull(charSequence);
            CarText carTextCreate = CarText.create(charSequence);
            this.b = carTextCreate;
            zj.TEXT_ONLY.b(carTextCreate);
            return this;
        }

        public Builder setDebugMessage(String str) {
            Objects.requireNonNull(str);
            this.j = str;
            return this;
        }

        public Builder(CarText carText) {
            Objects.requireNonNull(carText);
            this.c = carText;
        }
    }

    private MessageTemplate() {
        this.mIsLoading = false;
        this.mTitle = null;
        this.mMessage = null;
        this.mDebugMessage = null;
        this.mIcon = null;
        this.mHeaderAction = null;
        this.mActionStrip = null;
        this.mActionList = Collections.EMPTY_LIST;
        this.mHeader = null;
    }
}
